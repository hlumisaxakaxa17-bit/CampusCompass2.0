import 'dart:convert';

import '../models/building.dart';
import 'api_service.dart';

class BuildingService {
  final ApiService _api = ApiService();

  Future<List<Building>> getBuildings(int campusId) async {
    final response = await _api.get("Buildings");

    if (response.statusCode == 200) {
      final List<dynamic> data = jsonDecode(response.body);

      final buildings = data
          .map(
            (json) => Building.fromJson(
              json as Map<String, dynamic>,
            ),
          )
          .where((building) => building.campusId == campusId)
          .toList();

      return buildings;
    }

    throw Exception(
      "Failed to load buildings. "
      "Status code: ${response.statusCode}\n"
      "Response: ${response.body}",
    );
  }
}