class Campus {
  final int id;
  final String name;

  Campus({
    required this.id,
    required this.name,
  });

  factory Campus.fromJson(Map<String, dynamic> json) {
    return Campus(
      id: json['id'] as int,
      name: json['name'] as String,
    );
  }
}