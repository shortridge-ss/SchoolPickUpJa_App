import 'package:flutter/material.dart';
import '../services/database_service.dart';
import '../models/child.dart';

class AddChildScreen extends StatefulWidget {
  @override
  _AddChildScreenState createState() => _AddChildScreenState();
}

class _AddChildScreenState extends State<AddChildScreen> {
  final _nameController = TextEditingController();
  final _ageController = TextEditingController();
  final _schoolController = TextEditingController();
  String _selectedGrade = 'Pre-K';
  final List<String> _grades = ['Pre-K', 'Kindergarten', '1st Grade', '2nd Grade', '3rd Grade', '4th Grade', '5th Grade', '6th Grade'];

  Future<void> _saveChild() async {
    final user = await DatabaseService.instance.getCurrentUser();
    final child = Child(
      id: DateTime.now().millisecondsSinceEpoch.toString(),
      name: _nameController.text,
      age: int.parse(_ageController.text),
      grade: _selectedGrade,
      schoolName: _schoolController.text,
      parentEmail: user!.email,
    );
    await DatabaseService.instance.addChild(child);
    Navigator.pop(context);
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text('Add Child'), backgroundColor: Color(0xFF006341)),
      body: Padding(
        padding: EdgeInsets.all(16),
        child: Column(children: [
          TextField(controller: _nameController, decoration: InputDecoration(labelText: 'Child Name', border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)))),
          SizedBox(height: 15),
          TextField(controller: _ageController, keyboardType: TextInputType.number, decoration: InputDecoration(labelText: 'Age', border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)))),
          SizedBox(height: 15),
          DropdownButtonFormField(
            value: _selectedGrade,
            items: _grades.map((g) => DropdownMenuItem(value: g, child: Text(g))).toList(),
            onChanged: (v) => setState(() => _selectedGrade = v!),
            decoration: InputDecoration(labelText: 'Grade', border: OutlineInputBorder(borderRadius: BorderRadius.circular(10))),
          ),
          SizedBox(height: 15),
          TextField(controller: _schoolController, decoration: InputDecoration(labelText: 'School Name', border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)))),
          SizedBox(height: 30),
          ElevatedButton(onPressed: _saveChild, style: ElevatedButton.styleFrom(minimumSize: Size(double.infinity, 50)), child: Text('Save Child')),
        ]),
      ),
    );
  }
}
