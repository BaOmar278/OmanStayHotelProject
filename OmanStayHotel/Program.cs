using OmanStayHotel.Enums;
using OmanStayHotel.Models.compsitValue;
using OmanStayHotel.Models.MaimEntities;

using System;
using System.Collections.Generic;
using System.Linq;

namespace OmanStayHotel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var rooms = new List<Room>
            {
                new Room { RoomNumber = 101, type = RoomType.single, pricePerNight = 35, floorNumber = 1, status = RoomStatus.Available },
                new Room { RoomNumber = 102, type = RoomType.double_, pricePerNight = 55, floorNumber = 1, status = RoomStatus.Available },
                new Room { RoomNumber = 201, type = RoomType.suite, pricePerNight = 120, floorNumber = 2, status = RoomStatus.Maintentance }
            };

            var services = new List<AddOnService>
            {
                new AddOnService { ServiceID = 1, Name = "Breakfast", Description = "Morning buffet", CostPerUse = 5 },
                new AddOnService { ServiceID = 2, Name = "Spa", Description = "Luxury spa access", CostPerUse = 20 },
                new AddOnService { ServiceID = 3, Name = "Laundry", Description = "Clothing wash service", CostPerUse = 3 }
            };

            var guests = new List<Guest>
            {
                new Guest
                {
                    Id = 1,
                    fullName = new FullName { FirstName = "Asma", LastName = "BaOmar" },
                    NationalId = "G12345",
                    Notionality = "Omani",
                    email = "asma@example.com"
                }
            };

            var invoices = new List<Invoice>();
            var reservations = new List<Reservation>();
            var hotel = new HotelManegent(reservations, rooms, guests, invoices);

            Console.WriteLine("===============================================");
            Console.WriteLine("       Welcome to OmanStay Hotel System        ");
            Console.WriteLine("===============================================\n");

            Console.Write("Login as (1) Admin or (2) Customer: ");
            var roleInput = Console.ReadLine();
            bool isAdmin = roleInput == "1";

            if (isAdmin)
            {
                Console.WriteLine("\nAdmin Login Successful\n");
                bool running = true;
                while (running)
                {
                    Console.WriteLine("1. View all rooms");
                    Console.WriteLine("2. View rooms under maintenance");
                    Console.WriteLine("3. View loyal guests");
                    Console.WriteLine("4. View revenue for a month");
                    Console.WriteLine("5. Exit");
                    Console.Write("Choose an option: ");
                    var choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            foreach (var room in rooms)
                                Console.WriteLine($"Room {room.RoomNumber} - {room.type} - {room.status}");
                            break;

                        case "2":
                            var maintenanceRooms = hotel.GetRoomsUnderMaintenance();
                            foreach (var room in maintenanceRooms)
                                Console.WriteLine($"Room {room.RoomNumber} - {room.type}");
                            break;

                        case "3":
                            var loyalGuests = hotel.GetLoyalGuests();
                            foreach (var g in loyalGuests)
                                Console.WriteLine($"{g.fullName.FirstName} {g.fullName.LastName}");
                            break;

                        case "4":
                            Console.Write("Enter year: ");
                            int year = int.Parse(Console.ReadLine());
                            Console.Write("Enter month: ");
                            int month = int.Parse(Console.ReadLine());
                            Console.WriteLine($"Revenue for {month}/{year}: {hotel.GetMonthlyRevenue(year, month)} OMR");
                            break;

                        case "5":
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("\nCustomer Login Successful\n");
                bool active = true;
                var guest = guests.First();

                while (active)
                {
                    Console.WriteLine("1. View available rooms");
                    Console.WriteLine("2. Make a reservation");
                    Console.WriteLine("3. Exit");
                    Console.Write("Choose an option: ");
                    var option = Console.ReadLine();

                    switch (option)
                    {
                        case "1":
                            foreach (var r in rooms.Where(r => r.status == RoomStatus.Available))
                                Console.WriteLine($"Room {r.RoomNumber} - {r.type} - {r.pricePerNight} OMR per night");
                            break;

                        case "2":
                            Console.Write("Enter room number: ");
                            int roomNum = int.Parse(Console.ReadLine());
                            var chosenRoom = rooms.FirstOrDefault(r => r.RoomNumber == roomNum && r.status == RoomStatus.Available);
                            if (chosenRoom == null)
                            {
                                Console.WriteLine("Room not available.");
                                break;
                            }

                            Console.Write("Number of nights: ");
                            int nights = int.Parse(Console.ReadLine());

                            Console.WriteLine("Available Services:");
                            foreach (var s in services)
                                Console.WriteLine($"{s.ServiceID}. {s.Name} - {s.CostPerUse} OMR");

                            Console.Write("Select services (comma separated): ");
                            string input = Console.ReadLine();
                            var chosenServices = new List<AddOnService>();
                            if (!string.IsNullOrWhiteSpace(input))
                            {
                                var ids = input.Split(',').Select(x => int.Parse(x.Trim()));
                                foreach (var id in ids)
                                {
                                    var service = services.FirstOrDefault(s => s.ServiceID == id);
                                    if (service != null) chosenServices.Add(service);
                                }
                            }

                            var reservation = new Reservation
                            {
                                ReservationID = reservations.Count + 1,
                                CheckInDate = DateTime.Today,
                                CheckOutDate = DateTime.Today.AddDays(nights),
                                reservationStatus = ReservationStatus.confirmed,
                                Room = chosenRoom,
                                Guest = guest
                            };

                            reservation.ReservationServices = chosenServices.Select(s => new ReservationServices
                            {
                                Reservation = reservation,
                                AddOnService = s,
                                Quantity = 1
                            }).ToList();

                            var invoice = new Invoice
                            {
                                InvoiceId = invoices.Count + 1,
                                Date = DateOnly.FromDateTime(DateTime.Now),
                                TotalRoomCost = chosenRoom.pricePerNight * nights,
                                TotalServiceCost = reservation.TotalServiceCost,
                                VAT = reservation.VAT,
                                FinalAmount = reservation.TotalCost,
                                PaymentType = PaymentType.Card
                            };

                            invoices.Add(invoice);
                            reservation.Invoice = invoice;
                            reservations.Add(reservation);
                            chosenRoom.status = RoomStatus.Booked;

                            Console.WriteLine("Reservation completed successfully.");
                            Console.WriteLine($"Total: {invoice.FinalAmount} OMR");
                            break;

                        case "3":
                            active = false;
                            break;

                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }
                    Console.WriteLine();
                }
            }

            Console.WriteLine("System closed.");
        }
    }
}
