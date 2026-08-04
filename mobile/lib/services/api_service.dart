import 'dart:convert';
import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;

class ApiService {
  static const String baseUrl = "http://192.168.1.18:5169/api/off/login";

  Future<http.Response> post(
    String endpoint,
    Map<String, dynamic> body,
  ) async {
    final url = Uri.parse("$baseUrl/$endpoint");

    debugPrint("POST => $url");
    debugPrint("BODY => ${jsonEncode(body)}");

    final response = await http.post(
      url,
      headers: {
        "Content-Type": "application/json",
      },
      body: jsonEncode(body),
    );

    debugPrint("STATUS => ${response.statusCode}");
    debugPrint("RESPONSE => ${response.body}");

    return response;
  }
}