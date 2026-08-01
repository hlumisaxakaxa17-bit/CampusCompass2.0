import 'package:flutter/material.dart';

class HomeScreen extends StatelessWidget {
  const HomeScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text("NMU Indoor Navigation"),
        centerTitle: true,
        backgroundColor: Colors.blue,
        foregroundColor: Colors.white,
      ),
      body: Padding(
        padding: const EdgeInsets.all(20),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            const Text(
              "Welcome 👋",
              style: TextStyle(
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
                prefixIcon: const Icon(Icons.search),
                border: OutlineInputBorder(
                  borderRadius: BorderRadius.circular(15),
                ),
              ),
              onTap: () {
                // Search screen later
              },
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
                icon: const Icon(Icons.qr_code_scanner),
                label: const Text(
                  "Scan QR Code",
                  style: TextStyle(fontSize: 18),
                ),
                onPressed: () {
                  // QR Screen later
                },
              ),
            ),

            const SizedBox(height: 15),

            SizedBox(
              width: double.infinity,
              height: 60,
              child: ElevatedButton.icon(
                icon: const Icon(Icons.map),
                label: const Text(
                  "Campus Map",
                  style: TextStyle(fontSize: 18),
                ),
                onPressed: () {},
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
                    leading: Icon(Icons.location_on),
                    title: Text("Engineering Building"),
                    subtitle: Text("E101"),
                  ),
                  ListTile(
                    leading: Icon(Icons.location_on),
                    title: Text("Computer Lab"),
                    subtitle: Text("E205"),
                  ),
                  ListTile(
                    leading: Icon(Icons.location_on),
                    title: Text("Library"),
                    subtitle: Text("North Campus"),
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