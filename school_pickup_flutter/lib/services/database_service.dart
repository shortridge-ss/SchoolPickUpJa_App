import 'package:sqflite/sqflite.dart';
import 'package:path/path.dart';
import '../models/child.dart';
import '../models/trip.dart';
import '../models/user.dart';

class DatabaseService {
  static final DatabaseService _instance = DatabaseService._internal();
  static Database? _database;

  DatabaseService._internal();

  static DatabaseService get instance => _instance;

  Future<Database> get database async {
    if (_database != null) return _database!;
    _database = await _initDB('schoolpickup.db');
    return _database!;
  }

  Future<Database> _initDB(String filePath) async {
    final dbPath = await getDatabasesPath();
    final path = join(dbPath, filePath);
    return await openDatabase(path, version: 1, onCreate: _createDB);
  }

  Future _createDB(Database db, int version) async {
    await db.execute('''
      CREATE TABLE users (
        email TEXT PRIMARY KEY,
        fullName TEXT,
        phone TEXT,
        isLoggedIn INTEGER
      )
    ''');
    await db.execute('''
      CREATE TABLE children (
        id TEXT PRIMARY KEY,
        name TEXT,
        age INTEGER,
        grade TEXT,
        schoolName TEXT,
        parentEmail TEXT
      )
    ''');
    await db.execute('''
      CREATE TABLE trips (
        id TEXT PRIMARY KEY,
        childId TEXT,
        childName TEXT,
        parentEmail TEXT,
        pickupTime TEXT,
        pickupLocation TEXT,
        dropoffLocation TEXT,
        status TEXT,
        fare REAL
      )
    ''');
  }

  Future<User?> login(String email, String password) async {
    final db = await database;
    final result = await db.query('users', where: 'email = ?', whereArgs: [email]);
    if (result.isNotEmpty) {
      await db.update('users', {'isLoggedIn': 0});
      await db.update('users', {'isLoggedIn': 1}, where: 'email = ?', whereArgs: [email]);
      return User.fromMap(result.first);
    }
    return null;
  }

  Future<User?> register(User user) async {
    final db = await database;
    await db.insert('users', user.toMap(), conflictAlgorithm: ConflictAlgorithm.replace);
    return user;
  }

  Future<User?> getCurrentUser() async {
    final db = await database;
    final result = await db.query('users', where: 'isLoggedIn = 1');
    if (result.isNotEmpty) {
      return User.fromMap(result.first);
    }
    return null;
  }

  Future<void> logout() async {
    final db = await database;
    await db.update('users', {'isLoggedIn': 0});
  }

  Future<List<Child>> getChildren() async {
    final db = await database;
    final user = await getCurrentUser();
    if (user == null) return [];
    final result = await db.query('children', where: 'parentEmail = ?', whereArgs: [user.email]);
    return result.map((json) => Child.fromMap(json)).toList();
  }

  Future<void> addChild(Child child) async {
    final db = await database;
    await db.insert('children', child.toMap(), conflictAlgorithm: ConflictAlgorithm.replace);
  }

  Future<void> deleteChild(String id) async {
    final db = await database;
    await db.delete('children', where: 'id = ?', whereArgs: [id]);
  }

  Future<List<Trip>> getTrips() async {
    final db = await database;
    final user = await getCurrentUser();
    if (user == null) return [];
    final result = await db.query('trips', where: 'parentEmail = ?', whereArgs: [user.email]);
    return result.map((json) => Trip.fromMap(json)).toList();
  }

  Future<void> addTrip(Trip trip) async {
    final db = await database;
    await db.insert('trips', trip.toMap(), conflictAlgorithm: ConflictAlgorithm.replace);
  }

  Future<void> updateTripStatus(String id, String status) async {
    final db = await database;
    await db.update('trips', {'status': status}, where: 'id = ?', whereArgs: [id]);
  }

  Future<void> deleteTrip(String id) async {
    final db = await database;
    await db.delete('trips', where: 'id = ?', whereArgs: [id]);
  }
}
