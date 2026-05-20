class Trip {
  String id;
  String childId;
  String childName;
  String parentEmail;
  DateTime pickupTime;
  String pickupLocation;
  String dropoffLocation;
  String status;
  double fare;

  Trip({
    required this.id,
    required this.childId,
    required this.childName,
    required this.parentEmail,
    required this.pickupTime,
    required this.pickupLocation,
    required this.dropoffLocation,
    this.status = 'Pending',
    this.fare = 5.00,
  });

  Map<String, dynamic> toMap() {
    return {
      'id': id,
      'childId': childId,
      'childName': childName,
      'parentEmail': parentEmail,
      'pickupTime': pickupTime.toIso8601String(),
      'pickupLocation': pickupLocation,
      'dropoffLocation': dropoffLocation,
      'status': status,
      'fare': fare,
    };
  }

  factory Trip.fromMap(Map<String, dynamic> map) {
    return Trip(
      id: map['id'],
      childId: map['childId'],
      childName: map['childName'],
      parentEmail: map['parentEmail'],
      pickupTime: DateTime.parse(map['pickupTime']),
      pickupLocation: map['pickupLocation'],
      dropoffLocation: map['dropoffLocation'],
      status: map['status'],
      fare: map['fare'],
    );
  }
}
