using OmanStayHotel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmanStayHotel.Models.MaimEntities
{
    public class HotelManegent
    {
        private readonly List<Reservation> _reservations;
        private readonly List<Room> _rooms;
        private readonly List<Guest> _guests;
        private readonly List<Invoice> _invoices;

        public HotelManegent(List<Reservation> reservations, List<Room> rooms, List<Guest> guests, List<Invoice> invoices)
        {
            _reservations = reservations;
            _rooms = rooms;
            _guests = guests;
            _invoices = invoices;
        }
        public bool CanReserveRoom(int roomNumber)
        {
            return !_reservations.Any(r =>
                r.Room.RoomNumber == roomNumber &&
                r.reservationStatus == ReservationStatus.confirmed);
        }
        public bool CheckIn(int reservationId)
        {
            var reservation = _reservations.FirstOrDefault(r => r.ReservationID == reservationId);
            if (reservation == null) return false;

            if (reservation.reservationStatus != ReservationStatus.confirmed)
                return false;

            reservation.reservationStatus = ReservationStatus.Checked_in;
            reservation.Room.status = RoomStatus.Booked;

            return true;
        }
        public bool CheckOut(int reservationId)
        {
            var reservation = _reservations.FirstOrDefault(r => r.ReservationID == reservationId);
            if (reservation == null) return false;

            reservation.reservationStatus = ReservationStatus.Checked_out;
            reservation.Room.status = RoomStatus.Available;

            return true;
        }

        public List<Guest> GetLoyalGuests()
        {
            return _guests
                .Where(g => g.Reservations.Count(r => r.reservationStatus == ReservationStatus.Checked_out) > 3)
                .ToList();
        }

        public List<Room> GetRoomsUnderMaintenance()
        {
            return _rooms
                .Where(r => r.status == RoomStatus.Maintentance)
                .ToList();
        }
        public decimal GetMonthlyRevenue(int year, int month)
        {
            return _invoices
                .Where(i => i.Date.Year == year && i.Date.Month == month)
                .Sum(i => i.FinalAmount);
        }
    }
}
