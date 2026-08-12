import 'package:flutter/material.dart';

import '../../models/building.dart';
import '../../services/building_service.dart';
import '../floor/floor_screen.dart';

class BuildingScreen extends StatefulWidget {
  final int campusId;
  final String campusName;

  const BuildingScreen({
    super.key,
    required this.campusId,
    required this.campusName,
  });

  @override
  State<BuildingScreen> createState() => _BuildingScreenState();
}

class _BuildingScreenState extends State<BuildingScreen> {
  final BuildingService _buildingService = BuildingService();

  late Future<List<Building>> _buildings;

  @override
  void initState() {
    super.initState();

    _buildings = _buildingService.getBuildings(widget.campusId);
  }

  Future<void> reloadBuildings() async {
    setState(() {
      _buildings =
          _buildingService.getBuildings(widget.campusId);
    });
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: Text(widget.campusName),
        centerTitle: true,
        backgroundColor: Colors.blue,
        foregroundColor: Colors.white,
      ),

      body: FutureBuilder<List<Building>>(
        future: _buildings,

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
                      "Unable to load buildings",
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
                      onPressed: reloadBuildings,
                      child: const Text("Try Again"),
                    ),
                  ],
                ),
              ),
            );
          }

          final buildings = snapshot.data ?? [];

          if (buildings.isEmpty) {
            return const Center(
              child: Text(
                "No buildings found.",
                style: TextStyle(
                  fontSize: 18,
                ),
              ),
            );
          }

          return ListView.builder(
            padding: const EdgeInsets.all(20),
            itemCount: buildings.length,

            itemBuilder: (context, index) {
              final building = buildings[index];

              return Card(
                margin: const EdgeInsets.only(
                  bottom: 15,
                ),

                child: ListTile(
                  contentPadding:
                      const EdgeInsets.all(15),

                  leading: const CircleAvatar(
                    radius: 25,
                    child: Icon(Icons.business),
                  ),

                  title: Text(
                    building.name,
                    style: const TextStyle(
                      fontSize: 18,
                      fontWeight: FontWeight.bold,
                    ),
                  ),

                  subtitle: Text(
                    "Building ID: ${building.id}",
                  ),

                  trailing: const Icon(
                    Icons.arrow_forward_ios,
                    size: 18,
                  ),

                  onTap: () {
  Navigator.push(
    context,
    MaterialPageRoute(
      builder: (context) => FloorScreen(
        buildingId: building.id,
        buildingName: building.name,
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