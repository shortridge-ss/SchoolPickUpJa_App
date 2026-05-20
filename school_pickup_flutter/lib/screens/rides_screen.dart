import 'package:flutter/material.dart';
import '../services/database_service.dart';
import '../models/trip.dart';

class RidesScreen extends StatefulWidget {
  @override
  _RidesScreenState createState() => _RidesScreenState();
}

class _RidesScreenState extends State<RidesScreen> {
  List<Trip> _trips = [];

  Future<void> _loadTrips() async {
    final trips = await DatabaseService.instance.getTrips();
    setState(() => _trips = trips);
  }

  Future<void> _cancelTrip(String id) async {
    await DatabaseService.instance.updateTripStatus(id, 'Cancelled');
    await _loadTrips();
  }

  @override
  void initState() {
    super.initState();
    _loadTrips();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text('My Rides'), backgroundColor: Color(0xFF006341)),
      body: _trips.isEmpty
          ? Center(child: Text('No rides booked yet'))
          : ListView.builder(
              itemCount: _trips.length,
              itemBuilder: (context, index) {
                final trip = _trips[index];
                return Card(
                  margin: EdgeInsets.all(8),
                  child: ListTile(
                    title: Text(trip.childName, style: TextStyle(fontWeight: FontWeight.bold)),
                    subtitle: Text('${trip.pickupTime.month}/${trip.pickupTime.day} ${trip.pickupTime.hour}:${trip.pickupTime.minute}\n${trip.pickupLocation} to ${trip.dropoffLocation}'),
                    trailing: trip.status == 'Pending'
                        ? ElevatedButton(onPressed: () => _cancelTrip(trip.id), style: ElevatedButton.styleFrom(backgroundColor: Colors.red), child: Text('Cancel'))
                        : Container(),
                  ),
                );
              },
            ),
    );
  }
}
