class Room {
  final int id;
  final String roomNumber;
  final String description;
  final int floorId;
  final int floorNumber;

  Room({
    required this.id,
    required this.roomNumber,
    required this.description,
    required this.floorId,
    required this.floorNumber,
  });

  factory Room.fromJson(Map<String, dynamic> json) {
    return Room(
      id: json['id'] ?? 0,
      roomNumber: json['roomNumber'] ?? '',
      description: json['description'] ?? '',
      floorId: json['floorId'] ?? 0,
      floorNumber: json['floorNumber'] ?? 0,
    );
  }
}