import 'package:flutter/material.dart';

import '../../models/campus.dart';
import '../../services/campus_service.dart';
import '../building/building_screen.dart';

class CampusScreen extends StatefulWidget {
  const CampusScreen({super.key});

  @override
  State<CampusScreen> createState() => _CampusScreenState();
}

class _CampusScreenState extends State<CampusScreen> {
  final CampusService _campusService = CampusService();

  late Future<List<Campus>> _campuses;

  @override
  void initState() {
    super.initState();

    _campuses = _campusService.getCampuses();
  }

  Future<void> reloadCampuses() async {
    setState(() {
      _campuses = _campusService.getCampuses();
    });
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text(
          "Select Campus",
        ),
        centerTitle: true,
        backgroundColor: Colors.blue,
        foregroundColor: Colors.white,
      ),

      body: FutureBuilder<List<Campus>>(
        future: _campuses,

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
                      "Unable to load campuses",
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
                      onPressed: reloadCampuses,
                      child: const Text(
                        "Try Again",
                      ),
                    ),
                  ],
                ),
              ),
            );
          }

          final campuses = snapshot.data ?? [];

          if (campuses.isEmpty) {
            return const Center(
              child: Text(
                "No campuses found.",
                style: TextStyle(
                  fontSize: 18,
                ),
              ),
            );
          }

          return ListView.builder(
            padding: const EdgeInsets.all(20),
            itemCount: campuses.length,

            itemBuilder: (context, index) {
              final campus = campuses[index];

              return Card(
                margin: const EdgeInsets.only(
                  bottom: 15,
                ),

                child: ListTile(
                  contentPadding: const EdgeInsets.all(15),

                  leading: const CircleAvatar(
                    radius: 25,
                    child: Icon(
                      Icons.school,
                    ),
                  ),

                  title: Text(
                    campus.name,
                    style: const TextStyle(
                      fontSize: 18,
                      fontWeight: FontWeight.bold,
                    ),
                  ),

                  subtitle: Text(
                    "Campus ID: ${campus.id}",
                  ),

                  trailing: const Icon(
                    Icons.arrow_forward_ios,
                    size: 18,
                  ),

                  onTap: () {
  Navigator.push(
    context,
    MaterialPageRoute(
      builder: (context) => BuildingScreen(
        campusId: campus.id,
        campusName: campus.name,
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