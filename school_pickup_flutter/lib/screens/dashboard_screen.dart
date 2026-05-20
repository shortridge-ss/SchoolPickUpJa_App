import 'package:flutter/material.dart';
import '../services/database_service.dart';
import 'children_screen.dart';
import 'book_ride_screen.dart';
import 'rides_screen.dart';
import 'login_screen.dart';

class DashboardScreen extends StatefulWidget {
  @override
  _DashboardScreenState createState() => _DashboardScreenState();
}

class _DashboardScreenState extends State<DashboardScreen> {
  int _selectedIndex = 0;
  final List<Widget> _screens = [
    HomeScreen(),
    ChildrenScreen(),
    BookRideScreen(),
    RidesScreen(),
  ];

  Future<void> _logout() async {
    await DatabaseService.instance.logout();
    Navigator.pushReplacement(context, MaterialPageRoute(builder: (_) => LoginScreen()));
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: Text('School Pickup'),
        actions: [IconButton(icon: Icon(Icons.logout), onPressed: _logout)],
      ),
      body: _screens[_selectedIndex],
      bottomNavigationBar: BottomNavigationBar(
        type: BottomNavigationBarType.fixed,
        currentIndex: _selectedIndex,
        onTap: (index) => setState(() => _selectedIndex = index),
        items: [
          BottomNavigationBarItem(icon: Icon(Icons.home), label: 'Home'),
          BottomNavigationBarItem(icon: Icon(Icons.people), label: 'Children'),
          BottomNavigationBarItem(icon: Icon(Icons.car_rental), label: 'Book'),
          BottomNavigationBarItem(icon: Icon(Icons.history), label: 'Rides'),
        ],
      ),
    );
  }
}

class HomeScreen extends StatelessWidget {
  @override
  Widget build(BuildContext context) {
    return Center(
      child: Column(
        mainAxisAlignment: MainAxisAlignment.center,
        children: [
          Icon(Icons.school, size: 80, color: Color(0xFF006341)),
          SizedBox(height: 20),
          Text('Welcome to School Pickup!', style: TextStyle(fontSize: 24, fontWeight: FontWeight.bold, color: Color(0xFF006341))),
          SizedBox(height: 10),
          Text('Safe rides for your children', style: TextStyle(fontSize: 16)),
        ],
      ),
    );
  }
}
