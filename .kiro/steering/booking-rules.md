---
inclusion: always
---

# Changing a booking rule

The booking rules themselves are listed in `product.md` and implemented in `src/RoomBook.Core/Rules/BookingRules.cs`. This file says what must change together with a rule. The code cannot tell you this.

- Change `BookingRules` or `BookingService`, never a controller.
- Add or update a test in `tests/RoomBook.Tests` for the rule.
- Update the rule list in `README.md` and in `.kiro/steering/product.md`.
- Never change a rule to make a failing test pass. Stop and ask.
- A change to opening hours or to the maximum length is a business decision. Say who asked for it in the commit message.
