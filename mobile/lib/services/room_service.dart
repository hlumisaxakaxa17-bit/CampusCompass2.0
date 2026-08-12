import 'dart:convert';

import '../models/room.dart';
import 'api_service.dart';

class RoomService {
  final ApiService _api = ApiService();

  Future<List<Room>> getRoomsByFloor(int floorId) async {
    final response = await _api.get(
      "Rooms/floor/$floorId",
    );

    if (response.statusCode == 200) {
      final List<dynamic> data = jsonDecode(response.body);

      return data
          .map((json) => Room.fromJson(json))
          .toList();
    }

    throw Exception(
      "Failed to load rooms. Status code: ${response.statusCode}",
    );
  }

  Future<List<Room>> searchRooms(String query) async {
    final response = await _api.get(
      "Rooms/search?query=${Uri.encodeComponent(query)}",
    );

    if (response.statusCode == 200) {
      final List<dynamic> data = jsonDecode(response.body);

      return data
          .map((json) => Room.fromJson(json))
          .toList();
    }

    throw Exception(
      "Failed to search rooms. Status code: ${response.statusCode}",
    );
  }

  Future<Room?> getRoomById(int id) async {
    final response = await _api.get(
      "Rooms/$id",
    );

    if (response.statusCode == 200) {
      final data = jsonDecode(response.body);

      return Room.fromJson(data);
    }

    if (response.statusCode == 404) {
      return null;
    }

    throw Exception(
      "Failed to load room. Status code: ${response.statusCode}",
    );
  }
}