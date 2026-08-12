import 'package:flutter/material.dart';

import '../../services/auth_service.dart';
import '../login/login_screen.dart';
import '../campus/campus_screen.dart';

class HomeScreen extends StatefulWidget {
  const HomeScreen({super.key});

  @override
  State<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends State<HomeScreen> {
  final AuthService _authService = AuthService();

  String fullName = "Student";

  @override
  void initState() {
    super.initState();
    loadUser();
  }

  Future<void> loadUser() async {
    final name = await _authService.getFullName();

    if (!mounted) return;

    setState(() {
      fullName = name ?? "Student";
    });
  }

  Future<void> logout() async {
    await _authService.logout();

    if (!mounted) return;

    Navigator.pushAndRemoveUntil(
      context,
      MaterialPageRoute(
        builder: (_) => const LoginScreen(),
      ),
      (route) => false,
    );
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text(
          "NMU Indoor Navigation",
        ),
        centerTitle: true,
        backgroundColor: Colors.blue,
        foregroundColor: Colors.white,
        actions: [
          IconButton(
            icon: const Icon(
              Icons.logout,
            ),
            onPressed: logout,
          ),
        ],
      ),

      body: Padding(
        padding: const EdgeInsets.all(20),

        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(
              "Welcome, $fullName 👋",
              style: const TextStyle(
                fontSize: 30,
                fontWeight: FontWeight.bold,
              ),
            ),

            const SizedBox(height: 10),

            const Text(
              "Where would you like to go today?",
              style: TextStyle(
                color: Colors.grey,
                fontSize: 18,
              ),
            ),

            const SizedBox(height: 30),

            TextField(
              readOnly: true,
              decoration: InputDecoration(
                hintText: "Search destination...",
                prefixIcon: const Icon(
                  Icons.search,
                ),
                border: OutlineInputBorder(
                  borderRadius: BorderRadius.circular(15),
                ),
              ),
            ),

            const SizedBox(height: 35),

            const Text(
              "Quick Actions",
              style: TextStyle(
                fontWeight: FontWeight.bold,
                fontSize: 22,
              ),
            ),

            const SizedBox(height: 20),

            SizedBox(
              width: double.infinity,
              height: 60,
              child: ElevatedButton.icon(
                icon: const Icon(
                  Icons.map,
                ),
                label: const Text(
                  "Campus Map",
                  style: TextStyle(
                    fontSize: 18,
                  ),
                ),
                onPressed: () {
  Navigator.push(
    context,
    MaterialPageRoute(
      builder: (context) => const CampusScreen(),
    ),
  );
},
              ),
            ),

            const SizedBox(height: 35),

            const Text(
              "Recent Destinations",
              style: TextStyle(
                fontWeight: FontWeight.bold,
                fontSize: 22,
              ),
            ),

            const SizedBox(height: 15),

            Expanded(
              child: ListView(
                children: const [
                  ListTile(
                    leading: Icon(
                      Icons.location_on,
                    ),
                    title: Text(
                      "Engineering Building",
                    ),
                    subtitle: Text(
                      "E101",
                    ),
                  ),

                  ListTile(
                    leading: Icon(
                      Icons.location_on,
                    ),
                    title: Text(
                      "Computer Lab",
                    ),
                    subtitle: Text(
                      "E205",
                    ),
                  ),

                  ListTile(
                    leading: Icon(
                      Icons.location_on,
                    ),
                    title: Text(
                      "Library",
                    ),
                    subtitle: Text(
                      "North Campus",
                    ),
                  ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }
}