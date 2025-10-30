# 🏨 OmanStayHotel Management System

A C# Console Application designed to simulate hotel operations including reservations, room management, guest tracking, and billing.  
This project demonstrates key OOP principles and entity relationships through a realistic hotel management scenario.

---

## 📋 Overview

**OmanStayHotel** provides an interactive console interface that allows both **Admins** and **Customers** to manage hotel-related tasks.

### System Features
- **Admin Login**  
  - Add or manage rooms, guests, and services  
  - View hotel revenue by month  
  - Display loyal guests (stayed more than 3 times)  
  - Check rooms under maintenance  
  - View all reservations  

- **Customer Login**  
  - View available rooms  
  - Make a reservation  
  - Choose additional services  
  - Generate and view invoice  

---

## 🧩 Main Entities

| Entity | Description |
|--------|--------------|
| `Guest` | Holds guest details, including name, national ID, and phones |
| `Room` | Represents hotel rooms with type, price, and status |
| `Reservation` | Connects guests to rooms and services |
| `AddOnService` | Represents optional hotel services (spa, laundry, etc.) |
| `Invoice` | Stores payment details, cost breakdown, and VAT |
| `HotelManagement` | Core class handling business rules and reporting |

---

## ⚙️ Business Rules

1. A room can only have **one active reservation** at a time.  
2. **Total cost** = (PricePerNight × NumberOfNights) + (Sum of Service Costs) + VAT.  
3. Guests **cannot check-in** before the reservation is confirmed.  
4. When a guest checks out, the room status **automatically changes to “Available.”**  
5. The system can list:
   - Loyal guests (stayed more than 3 times)  
   - Rooms currently under maintenance  
   - Revenue for a specific month  


2. 🧑‍💻 Team Members
Name	:
1. Asma Mohammed BaOmar
2. Ruwaida AbdulSallam Alshanfari
3. Noura Khalifa Al maqbali
4. Azhar Saif Al Saadi
5. Tharaya Ibrahim Al Maqbali
	
	
	
	
