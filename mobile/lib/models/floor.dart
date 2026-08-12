class Floor {
  final int id;
  final int number;
  final int buildingId;
  final String buildingName;

  Floor({
    required this.id,
    required this.number,
    required this.buildingId,
    required this.buildingName,
  });

  factory Floor.fromJson(Map<String, dynamic> json) {
    return Floor(
      id: json['id'] as int,
      number: json['number'] as int,
      buildingId: json['buildingId'] as int,
      buildingName: json['buildingName'] as String? ?? '',
    );
  }
}