import 'dart:convert';

import '../models/campus.dart';
import 'api_service.dart';

class CampusService {
  final ApiService _api = ApiService();

  Future<List<Campus>> getCampuses() async {
    final response = await _api.get("Campuses");

    if (response.statusCode == 200) {
      final List<dynamic> data = jsonDecode(response.body);

      return data
          .map(
            (json) => Campus.fromJson(
              json as Map<String, dynamic>,
            ),
          )
          .toList();
    }

    throw Exception(
      "Failed to load campuses. "
      "Status code: ${response.statusCode}\n"
      "Response: ${response.body}",
    );
  }
}