class Child {
  String id;
  String name;
  int age;
  String grade;
  String schoolName;
  String parentEmail;

  Child({
    required this.id,
    required this.name,
    required this.age,
    required this.grade,
    required this.schoolName,
    required this.parentEmail,
  });

  Map<String, dynamic> toMap() {
    return {
      'id': id,
      'name': name,
      'age': age,
      'grade': grade,
      'schoolName': schoolName,
      'parentEmail': parentEmail,
    };
  }

  factory Child.fromMap(Map<String, dynamic> map) {
    return Child(
      id: map['id'],
      name: map['name'],
      age: map['age'],
      grade: map['grade'],
      schoolName: map['schoolName'],
      parentEmail: map['parentEmail'],
    );
  }
}
