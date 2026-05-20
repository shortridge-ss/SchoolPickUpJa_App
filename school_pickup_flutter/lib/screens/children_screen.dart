import 'package:flutter/material.dart';
import '../services/database_service.dart';
import '../models/child.dart';
import 'add_child_screen.dart';

class ChildrenScreen extends StatefulWidget {
  @override
  _ChildrenScreenState createState() => _ChildrenScreenState();
}

class _ChildrenScreenState extends State<ChildrenScreen> {
  List<Child> _children = [];

  Future<void> _loadChildren() async {
    final children = await DatabaseService.instance.getChildren();
    setState(() => _children = children);
  }

  Future<void> _deleteChild(String id) async {
    await DatabaseService.instance.deleteChild(id);
    await _loadChildren();
  }

  @override
  void initState() {
    super.initState();
    _loadChildren();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text('My Children'), backgroundColor: Color(0xFF006341)),
      body: _children.isEmpty
          ? Center(child: Text('No children added yet'))
          : ListView.builder(
              itemCount: _children.length,
              itemBuilder: (context, index) {
                final child = _children[index];
                return Card(
                  margin: EdgeInsets.all(8),
                  child: ListTile(
                    leading: CircleAvatar(backgroundColor: Color(0xFF006341), child: Text(child.name[0], style: TextStyle(color: Colors.white))),
                    title: Text(child.name, style: TextStyle(fontWeight: FontWeight.bold)),
                    subtitle: Text('${child.grade} - Age ${child.age}\n${child.schoolName}'),
                    trailing: IconButton(icon: Icon(Icons.delete, color: Colors.red), onPressed: () => _deleteChild(child.id)),
                  ),
                );
              },
            ),
      floatingActionButton: FloatingActionButton(
        backgroundColor: Color(0xFF006341),
        child: Icon(Icons.add),
        onPressed: () => Navigator.push(context, MaterialPageRoute(builder: (_) => AddChildScreen())).then((_) => _loadChildren()),
      ),
    );
  }
}
