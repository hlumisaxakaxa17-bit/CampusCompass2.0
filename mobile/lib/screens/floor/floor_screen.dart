import 'package:flutter/material.dart';

import '../../models/floor.dart';
import '../../services/floor_service.dart';
import '../room/room_screen.dart';

class FloorScreen extends StatefulWidget {
  final int buildingId;
  final String buildingName;

  const FloorScreen({
    super.key,
    required this.buildingId,
    required this.buildingName,
  });

  @override
  State<FloorScreen> createState() => _FloorScreenState();
}

class _FloorScreenState extends State<FloorScreen> {
  final FloorService _floorService = FloorService();

  late Future<List<Floor>> _floors;

  @override
  void initState() {
    super.initState();

    _floors = _floorService.getFloorsByBuilding(
      widget.buildingId,
    );
  }

  Future<void> reloadFloors() async {
    setState(() {
      _floors = _floorService.getFloorsByBuilding(
        widget.buildingId,
      );
    });
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: Text(widget.buildingName),
        centerTitle: true,
        backgroundColor: Colors.blue,
        foregroundColor: Colors.white,
      ),
      body: FutureBuilder<List<Floor>>(
        future: _floors,
        builder: (context, snapshot) {
          if (snapshot.connectionState ==
              ConnectionState.waiting) {
            return const Center(
              child: CircularProgressIndicator(),
            );
          }

          if (snapshot.hasError) {
            return Center(
              child: Padding(
                padding: const EdgeInsets.all(20),
                child: Column(
                  mainAxisAlignment:
                      MainAxisAlignment.center,
                  children: [
                    const Icon(
                      Icons.error_outline,
                      size: 60,
                      color: Colors.red,
                    ),

                    const SizedBox(height: 20),

                    const Text(
                      "Unable to load floors",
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
                      onPressed: reloadFloors,
                      child: const Text("Try Again"),
                    ),
                  ],
                ),
              ),
            );
          }

          final floors = snapshot.data ?? [];

          if (floors.isEmpty) {
            return const Center(
              child: Text(
                "No floors found.",
                style: TextStyle(
                  fontSize: 18,
                ),
              ),
            );
          }

          return ListView.builder(
            padding: const EdgeInsets.all(20),
            itemCount: floors.length,
            itemBuilder: (context, index) {
              final floor = floors[index];

              return Card(
                margin: const EdgeInsets.only(
                  bottom: 15,
                ),
                child: ListTile(
                  contentPadding:
                      const EdgeInsets.all(15),

                  leading: const CircleAvatar(
                    radius: 25,
                    child: Icon(
                      Icons.layers,
                    ),
                  ),

                  title: Text(
                    "Floor ${floor.number}",
                    style: const TextStyle(
                      fontSize: 18,
                      fontWeight: FontWeight.bold,
                    ),
                  ),

                  subtitle: Text(
                    "Floor ID: ${floor.id}",
                  ),

                  trailing: const Icon(
                    Icons.arrow_forward_ios,
                    size: 18,
                  ),

                  onTap: () {
  Navigator.push(
  context,
  MaterialPageRoute(
    builder: (context) => RoomScreen(
      floorId: floor.id,
      floorNumber: floor.number,
    ),
  ),
);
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