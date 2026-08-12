import 'package:flutter/material.dart';

import '../../models/room.dart';
import '../../services/room_service.dart';

class RoomScreen extends StatefulWidget {
  final int floorId;
  final int floorNumber;

  const RoomScreen({
    super.key,
    required this.floorId,
    required this.floorNumber,
  });

  @override
  State<RoomScreen> createState() => _RoomScreenState();
}

class _RoomScreenState extends State<RoomScreen> {
  final RoomService _roomService = RoomService();

  late Future<List<Room>> _rooms;

  @override
  void initState() {
    super.initState();

    _rooms = _roomService.getRoomsByFloor(widget.floorId);
  }

  Future<void> reloadRooms() async {
    setState(() {
      _rooms = _roomService.getRoomsByFloor(widget.floorId);
    });
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: Text(
          "Floor ${widget.floorNumber} Rooms",
        ),
        centerTitle: true,
        backgroundColor: Colors.blue,
        foregroundColor: Colors.white,
      ),
      body: FutureBuilder<List<Room>>(
        future: _rooms,
        builder: (context, snapshot) {
          if (snapshot.connectionState == ConnectionState.waiting) {
            return const Center(
              child: CircularProgressIndicator(),
            );
          }

          if (snapshot.hasError) {
            return Center(
              child: Padding(
                padding: const EdgeInsets.all(20),
                child: Column(
                  mainAxisAlignment: MainAxisAlignment.center,
                  children: [
                    const Icon(
                      Icons.error_outline,
                      size: 60,
                      color: Colors.red,
                    ),

                    const SizedBox(height: 20),

                    const Text(
                      "Unable to load rooms",
                      textAlign: TextAlign.center,
                      style: TextStyle(
                        fontSize: 22,
                        fontWeight: FontWeight.bold,
                      ),
                    ),

                    const SizedBox(height: 10),

                    Text(
                      snapshot.error.toString(),
                      textAlign: TextAlign.center,
                    ),

                    const SizedBox(height: 20),

                    ElevatedButton(
                      onPressed: reloadRooms,
                      child: const Text(
                        "Try Again",
                      ),
                    ),
                  ],
                ),
              ),
            );
          }

          final rooms = snapshot.data ?? [];

          if (rooms.isEmpty) {
            return const Center(
              child: Text(
                "No rooms found on this floor.",
                style: TextStyle(
                  fontSize: 18,
                ),
              ),
            );
          }

          return ListView.builder(
            padding: const EdgeInsets.all(20),
            itemCount: rooms.length,
            itemBuilder: (context, index) {
              final room = rooms[index];

              return Card(
                margin: const EdgeInsets.only(
                  bottom: 15,
                ),
                child: ListTile(
                  contentPadding: const EdgeInsets.all(15),

                  leading: const CircleAvatar(
                    radius: 25,
                    child: Icon(
                      Icons.meeting_room,
                    ),
                  ),

                  title: Text(
                    room.roomNumber,
                    style: const TextStyle(
                      fontSize: 18,
                      fontWeight: FontWeight.bold,
                    ),
                  ),

                  subtitle: Text(
                    room.description.isEmpty
                        ? "Room on Floor ${room.floorNumber}"
                        : room.description,
                  ),

                  trailing: const Icon(
                    Icons.arrow_forward_ios,
                    size: 18,
                  ),

                  onTap: () {
                    // Navigation to the room will be added later.
                  },
                ),
              );
            },
          );
        },
      ),
    );
  }
}