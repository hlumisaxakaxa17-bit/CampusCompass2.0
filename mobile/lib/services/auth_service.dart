import 'dart:convert';

import 'package:flutter/foundation.dart';
import 'package:shared_preferences/shared_preferences.dart';

import 'api_service.dart';

class AuthService {
  final ApiService _api = ApiService();

  Future<bool> login(String studentNumber, String password) async {
    try {
      final response = await _api.post(
        "Auth/login",
        {
          "studentNumber": studentNumber,
          "password": password,
        },
      );

      debugPrint("Status Code: ${response.statusCode}");
      debugPrint("Response Body: ${response.body}");

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);

        final prefs = await SharedPreferences.getInstance();

        await prefs.setString("token", data["token"]);

        return true;
      }

      return false;
    } catch (e) {
      debugPrint("AUTH ERROR: $e");
      rethrow;
    }
  }
}