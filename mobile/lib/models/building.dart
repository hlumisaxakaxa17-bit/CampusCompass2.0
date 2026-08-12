class Building {
  final int id;
  final String name;
  final int campusId;

  Building({
    required this.id,
    required this.name,
    required this.campusId,
  });

  factory Building.fromJson(Map<String, dynamic> json) {
    return Building(
      id: json['id'] as int,
      name: json['name'] as String,
      campusId: json['campusId'] as int,
    );
  }
}