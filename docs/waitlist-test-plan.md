# Test plan: waitlist for meeting rooms

Source: `.kiro/specs/waitlist/requirements.md`. One test case for every acceptance criterion.

**Setup for every test:** room Oak is booked by Dana Levi on 11 January 2027, 09:00 to 10:00. The time is 07:00.

| # | Criterion | Steps | Expected result |
|---|---|---|---|
| 1 | 1.1 | Yoav joins the waitlist for Oak, 09:00 to 10:00. Then Noa joins. | Both are on the waitlist. Yoav is first. |
| 2 | 1.2 | Yoav joins the waitlist for Oak, 11:00 to 12:00. | Rejected: the room is free and can be booked. |
| 3 | 1.3 | Yoav joins the waitlist for Oak, 09:00 to 10:00, twice. | The second request is rejected. |
| 4 | 1.4 | Yoav joins the waitlists of Oak, Pine and Cedar for 09:00 to 10:00, then of Olive. | The fourth request is rejected. |
| 5 | 1.5 | Yoav joins the waitlist for Oak, 09:15 to 10:00. | Rejected with the message of the 30-minute rule. |
| 6 | 2.1 | Yoav joins, then leaves. | The waitlist is empty. |
| 7 | 2.2 | Noa leaves a waitlist she is not on. | Rejected. |
| 8 | 3.1 | Yoav is on the waitlist. Dana cancels at 07:00. | Oak is held for Yoav until 07:15. |
| 9 | 3.2 | While Oak is held for Yoav, Noa books Oak for 09:00 to 10:00. | Rejected. |
| 10 | 3.3 | Nobody is on the waitlist. Dana cancels. Noa books Oak. | The booking succeeds immediately. |
| 11 | 3.4 | The time is 08:50. Yoav is on the waitlist. Dana cancels. | Oak is held for Yoav until 09:00, not 09:05. |
| 12 | 4.1 | Oak is held for Yoav. Yoav confirms at 07:10. | Oak is booked by Yoav. Yoav is on no waitlist for 09:00 to 10:00. |
| 13 | 4.2 | Yoav and Noa are on the waitlist. Dana cancels at 07:00. Nobody confirms. The time is 07:16. | Yoav is removed. Oak is held for Noa until 07:31. |
| 14 | 4.3 | Only Yoav is on the waitlist. Dana cancels. Nobody confirms. The time is 07:16. | Oak can be booked by anyone. |
| 15 | 5.1 | Yoav is on the waitlist. The time is 09:00. | Yoav's entry is removed. |
| 16 | 6.1 | Oak is held for Yoav. Yoav asks for his offers. | Oak is returned, with 07:15 as the end of the hold. |

## Automated so far

Test cases 1 to 7 are covered by `tests/RoomBook.Tests/WaitlistServiceTests.cs`. Test cases 8 to 16 wait for tasks 3 to 5.
