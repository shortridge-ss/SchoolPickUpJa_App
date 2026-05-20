import 'package:flutter/material.dart';
import '../services/database_service.dart';
import '../models/user.dart';
import 'dashboard_screen.dart';

class RegisterScreen extends StatefulWidget {
  @override
  _RegisterScreenState createState() => _RegisterScreenState();
}

class _RegisterScreenState extends State<RegisterScreen> {
  final _nameController = TextEditingController();
  final _emailController = TextEditingController();
  final _phoneController = TextEditingController();
  final _passwordController = TextEditingController();

  Future<void> _register() async {
    final user = User(
      email: _emailController.text.trim(),
      fullName: _nameController.text.trim(),
      phone: _phoneController.text.trim(),
      isLoggedIn: true,
    );
    await DatabaseService.instance.register(user);
    Navigator.pushReplacement(context, MaterialPageRoute(builder: (_) => DashboardScreen()));
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text('Register'), backgroundColor: Color(0xFF006341)),
      body: Padding(
        padding: EdgeInsets.all(24),
        child: Column(children: [
          TextField(controller: _nameController, decoration: InputDecoration(labelText: 'Full Name', border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)))),
          SizedBox(height: 15),
          TextField(controller: _emailController, decoration: InputDecoration(labelText: 'Email', border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)))),
          SizedBox(height: 15),
          TextField(controller: _phoneController, decoration: InputDecoration(labelText: 'Phone', border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)))),
          SizedBox(height: 15),
          TextField(controller: _passwordController, obscureText: true, decoration: InputDecoration(labelText: 'Password', border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)))),
          SizedBox(height: 30),
          ElevatedButton(onPressed: _register, style: ElevatedButton.styleFrom(minimumSize: Size(double.infinity, 50)), child: Text('Register')),
        ]),
      ),
    );
  }
}
