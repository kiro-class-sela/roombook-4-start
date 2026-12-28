# Tasks: waitlist for meeting rooms

- [x] 1. Waitlist entry and storage
  - Add `WaitlistEntry` and `IWaitlistRepository` with a JSON implementation.
  - _Requirements: 1.1_

- [x] 2. Join and leave
  - Add `WaitlistService.Join` and `WaitlistService.Leave`, with tests.
  - _Requirements: 1.1, 1.2, 1.3, 1.4, 1.5, 2.1, 2.2_

- [ ] 3. Hold a freed room
  - Change `BookingService.Cancel` to start a hold when the waitlist is not empty.
  - Change `BookingService.Book` to reject a held room.
  - _Requirements: 3.1, 3.2, 3.3, 3.4_

- [ ] 4. Confirm, pass and expire
  - Add `WaitlistService.Confirm`. Resolve expired holds and expired entries on every call.
  - _Requirements: 4.1, 4.2, 4.3, 5.1_

- [ ] 5. Offers and API
  - Add `WaitlistService.OffersFor` and `WaitlistController`.
  - _Requirements: 6.1_

- [ ] 6. Documentation
  - Update `README.md` and `.kiro/steering/product.md`: RoomBook now has a waitlist.
