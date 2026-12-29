# Message for the other agent: the terminology server's reply shape, and R125's gate

**Written 2026-12-26 by the planning agent, for the owner to forward.** **Forwarded and answered on 2026-12-28:** the gate is passed, the member names and types are in `lookup-replies/reply-members.md`, and the cap on ids is ruled at 25 (R976). One thing the answer did not give, the literal words a description's `type` takes, is asked in `message-synonym-words.md` (R980). The text below is the message as it was sent. It asks
for facts only the agent with the server's key can give (`design-rulings.md`, R504, R506).
The planning agent has no key and makes no request to the server beyond its one public
route.

---

Please answer five points about the SNOMED terminology server, for Milestone 40's plan for
the `retrieve` node (`docs/customizable-workflow/m40/plan-15-retrieve.md`). **Send member
names and types only. Send no concept id, no term and no other content of a reply:** the
repository is public, and the plan's test replies are written by hand with invented content.

1. **R125's gate.** Confirm that both `POST` routes the engine will call answer through the
   server's access rule on the branch `MAIN/2025-11-30`: the search by term, and the bulk
   load of concepts by id. Say the status each returned and the date and time of the check.
   Make read requests only.
2. **The shape of one real reply of each route.** For each, list every member's name and
   its type (string, number, boolean, object, list), nested members included. In
   particular:
   - in the search reply, where the concept ids are;
   - in the bulk-load reply, the members that hold a concept's id, its preferred term, its
     full name, and whether it is active;
   - in the bulk-load reply, the list of a concept's descriptions, and for one description
     the members that say it is a synonym, that it is active, and its language.
3. **The request of the bulk load.** The name of the body member that carries the ids.
4. **Two behaviours of the bulk load.** Whether the reply keeps the order of the ids asked
   for, and what it returns for an id the server does not hold (left out, an error, or an
   entry that says so).

5. **The size of a bulk-load reply for 50 ids** (added 2026-12-26, R564). Load 50 concept
   ids in one request and say the reply's size in bytes and the time it took. Say also
   whether the server has a limit on the number of ids in one request, and what it answers
   above it. The engine's cap on ids in one request is set from this.

Please also say which edition and version the server reported when you checked.
