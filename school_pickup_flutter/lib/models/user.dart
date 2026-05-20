class User {
  String email;
  String fullName;
  String phone;
  bool isLoggedIn;

  User({
    required this.email,
    required this.fullName,
    this.phone = '',
    this.isLoggedIn = false,
  });

  Map<String, dynamic> toMap() {
    return {
      'email': email,
      'fullName': fullName,
      'phone': phone,
      'isLoggedIn': isLoggedIn ? 1 : 0,
    };
  }

  factory User.fromMap(Map<String, dynamic> map) {
    return User(
      email: map['email'],
      fullName: map['fullName'],
      phone: map['phone'],
      isLoggedIn: map['isLoggedIn'] == 1,
    );
  }
}
