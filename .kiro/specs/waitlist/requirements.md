# Requirements: waitlist for meeting rooms

## Introduction

A person who wanted a room that is already booked can wait for it. When the booking is cancelled, the room is held for the first person on the waitlist, for a limited time.

Source: `docs/waitlist-business-requirements.md`, draft 2.

## Decisions made during analysis

| Question raised by Analyze Requirements | Decision |
|---|---|
| Requirement 3 holds a freed room for 15 minutes. Requirement 7 lets anyone book it immediately. Both cannot be true. | A freed room is held only when its waitlist is not empty. With an empty waitlist it can be booked immediately. |
| "Notified promptly" has no measurable meaning, and RoomBook does not send notifications. | Notification is out of scope. RoomBook exposes the held offers of a person through the API. |
| What happens when the hold starts less than 15 minutes before the meeting? | The hold ends when the time range starts. |

## Requirements

### Requirement 1: Join a waitlist

**User story:** As an employee, I want to join the waitlist of a room that is taken, so that I get the room if it becomes free.

#### Acceptance criteria

1. WHEN a person asks to join the waitlist for a room and a time range in which the room is booked, THE SYSTEM SHALL add the person to the end of that waitlist.
2. IF the room is free in that time range, THEN THE SYSTEM SHALL reject the request and say that the room can be booked.
3. IF the person is already on that waitlist, THEN THE SYSTEM SHALL reject the request.
4. IF the person is already on the waitlists of three rooms for the same time range, THEN THE SYSTEM SHALL reject the request.
5. IF the time range breaks one of the booking rules, THEN THE SYSTEM SHALL reject the request with the message of that rule.

### Requirement 2: Leave a waitlist

**User story:** As an employee, I want to leave a waitlist, so that I am not offered a room I no longer need.

#### Acceptance criteria

1. WHEN a person asks to leave a waitlist they are on, THE SYSTEM SHALL remove their entry.
2. IF the person is not on that waitlist, THEN THE SYSTEM SHALL reject the request.

### Requirement 3: Hold a freed room

**User story:** As an employee on a waitlist, I want the room to be held for me when it becomes free, so that nobody takes it before I answer.

#### Acceptance criteria

1. WHEN a booking is cancelled and the waitlist for that room and time range is not empty, THE SYSTEM SHALL hold the room for the first person on the waitlist for 15 minutes.
2. WHILE a room is held, THE SYSTEM SHALL reject every booking of that room that overlaps the held time range, except a confirmation by the person it is held for.
3. WHEN a booking is cancelled and the waitlist for that room and time range is empty, THE SYSTEM SHALL make the room available for booking immediately.
4. IF the held time range starts before the 15 minutes end, THEN THE SYSTEM SHALL end the hold when the time range starts.

### Requirement 4: Confirm or pass

**User story:** As the person a room is held for, I want to confirm it, so that the room is booked in my name.

#### Acceptance criteria

1. WHEN the person a room is held for confirms within the holding time, THE SYSTEM SHALL create the booking in their name and remove them from every waitlist for that time range.
2. WHEN the holding time ends without a confirmation, THE SYSTEM SHALL remove that person from the waitlist and hold the room for the next person, for 15 minutes.
3. WHEN the holding time ends without a confirmation and the waitlist is empty, THE SYSTEM SHALL make the room available for booking.

### Requirement 5: Expire

#### Acceptance criteria

1. WHEN the time range of a waitlist entry starts, THE SYSTEM SHALL remove the entry.

### Requirement 6: See my offers

**User story:** As an employee, I want to see the rooms that are held for me, so that I can confirm them.

#### Acceptance criteria

1. WHEN a person asks for their offers, THE SYSTEM SHALL return every room that is currently held for them, with the time at which the hold ends.
