import 'dart:convert';

import '../models/floor.dart';
import 'api_service.dart';

class FloorService {
  final ApiService _api = ApiService();

  Future<List<Floor>> getFloorsByBuilding(int buildingId) async {
    final response = await _api.get(
      "Floors/building/$buildingId",
    );

    if (response.statusCode == 200) {
      final List<dynamic> data = jsonDecode(response.body);

      return data
          .map(
            (json) => Floor.fromJson(
              json as Map<String, dynamic>,
            ),
          )
          .toList();
    }

    throw Exception(
      "Failed to load floors. "
      "Status code: ${response.statusCode}\n"
      "Response: ${response.body}",
    );
  }
}