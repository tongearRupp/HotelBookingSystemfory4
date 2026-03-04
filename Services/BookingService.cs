using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using HotelBookingSystem.Patterns.Observer;
using System;
using System.Collections.Generic;

namespace HotelBookingSystem.Services
{
    public class BookingService : ISubject
    {
        private readonly List<IObserver> _observers = new();

        private readonly BookingRepository _bookingRepo = new();
        private readonly RoomRepository _roomRepo = new();

        public void Attach(IObserver observer)
        {
            if (!_observers.Contains(observer)) _observers.Add(observer);
        }

        public void Detach(IObserver observer) => _observers.Remove(observer);

        public void Notify(string message)
        {
            foreach (var obs in _observers) obs.Update(message);
        }

        public int CreateBooking(int roomId, int guestId, DateTime checkIn, DateTime checkOut)
        {
            if (checkOut.Date <= checkIn.Date)
                throw new ArgumentException("Check-out must be after Check-in.");

            var booking = new Booking
            {
                RoomId = roomId,
                GuestId = guestId,
                CheckInDate = checkIn.Date,
                CheckOutDate = checkOut.Date,
                Status = BookingStatus.Reserved
            };

            var id = _bookingRepo.Add(booking);
            _roomRepo.UpdateStatus(roomId, RoomStatus.Reserved);

            Notify("Booking created ✅ Room set to Reserved");
            return id;
        }

        public void CheckIn(int bookingId, int roomId)
        {
            _bookingRepo.UpdateStatus(bookingId, BookingStatus.CheckedIn);
            _roomRepo.UpdateStatus(roomId, RoomStatus.Occupied);
            Notify("Check-in ✅ Room = Occupied");
        }

        public void CheckOut(int bookingId, int roomId)
        {
            _bookingRepo.UpdateStatus(bookingId, BookingStatus.CheckedOut);
            _roomRepo.UpdateStatus(roomId, RoomStatus.Available);
            Notify("Check-out ✅ Room = Available");
        }
    }
}