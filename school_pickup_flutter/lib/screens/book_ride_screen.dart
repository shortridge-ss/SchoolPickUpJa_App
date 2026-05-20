import 'package:flutter/material.dart';
import '../services/database_service.dart';
import '../models/child.dart';
import '../models/trip.dart';

class BookRideScreen extends StatefulWidget {
  @override
  _BookRideScreenState createState() => _BookRideScreenState();
}

class _BookRideScreenState extends State<BookRideScreen> {
  List<Child> _children = [];
  Child? _selectedChild;
  final _pickupController = TextEditingController();
  final _dropoffController = TextEditingController();
  DateTime _pickupDate = DateTime.now();
  TimeOfDay _pickupTime = TimeOfDay(hour: 15, minute: 0);

  Future<void> _loadChildren() async {
    final children = await DatabaseService.instance.getChildren();
    setState(() {
      _children = children;
      if (children.isNotEmpty) _selectedChild = children.first;
    });
  }

  Future<void> _bookRide() async {
    final user = await DatabaseService.instance.getCurrentUser();
    final trip = Trip(
      id: DateTime.now().millisecondsSinceEpoch.toString(),
      childId: _selectedChild!.id,
      childName: _selectedChild!.name,
      parentEmail: user!.email,
      pickupTime: DateTime(_pickupDate.year, _pickupDate.month, _pickupDate.day, _pickupTime.hour, _pickupTime.minute),
      pickupLocation: _pickupController.text,
      dropoffLocation: _dropoffController.text,
    );
    await DatabaseService.instance.addTrip(trip);
    ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('Ride booked!')));
    Navigator.pop(context);
  }

  @override
  void initState() {
    super.initState();
    _loadChildren();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text('Book a Ride'), backgroundColor: Color(0xFF006341)),
      body: Padding(
        padding: EdgeInsets.all(16),
        child: Column(children: [
          DropdownButtonFormField(
            value: _selectedChild,
            items: _children.map((c) => DropdownMenuItem(value: c, child: Text(c.name))).toList(),
            onChanged: (v) => setState(() => _selectedChild = v),
            decoration: InputDecoration(labelText: 'Select Child', border: OutlineInputBorder(borderRadius: BorderRadius.circular(10))),
          ),
          SizedBox(height: 15),
          TextField(controller: _pickupController, decoration: InputDecoration(labelText: 'Pickup Location', border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)))),
          SizedBox(height: 15),
          TextField(controller: _dropoffController, decoration: InputDecoration(labelText: 'Dropoff Location', border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)))),
          SizedBox(height: 15),
          ListTile(title: Text('Pickup Date'), trailing: Text('${_pickupDate.month}/${_pickupDate.day}/${_pickupDate.year}'), onTap: () async {
            final date = await showDatePicker(context: context, initialDate: _pickupDate, firstDate: DateTime.now(), lastDate: DateTime.now().add(Duration(days: 30)));
            if (date != null) setState(() => _pickupDate = date);
          }),
          ListTile(title: Text('Pickup Time'), trailing: Text(_pickupTime.format(context)), onTap: () async {
            final time = await showTimePicker(context: context, initialTime: _pickupTime);
            if (time != null) setState(() => _pickupTime = time);
          }),
          SizedBox(height: 30),
          ElevatedButton(onPressed: _bookRide, style: ElevatedButton.styleFrom(minimumSize: Size(double.infinity, 50)), child: Text('Book Ride')),
        ]),
      ),
    );
  }
}
