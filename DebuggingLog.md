# Debugging and Testing Log

| # | Feature | Test input | Boundary / case tested | Expected | Actual result | Bug found? | Code adjustment |
|---|---------|------------|------------------------|----------|---------------|------------|-----------------|
| 1 | CustomMap | Put 101 and 117 | Collision (same bucket) | Count 2 | Count 2 | No | None |
| 2 | CustomMap | Put 101 twice | Update existing key | Name changes, count stays 2 | Passed | No | None |
| 3 | CustomMap | TryGet 999 | Missing key | False | False | No | None |
| 4 | CustomMap | Remove 101 | Remove from a chain | Count 1, 117 still found | Passed | No | None |
| 5 | Register Patient | ID 101, valid details | Normal input | "Patient registered." | Passed | No | None |
| 6 | Register Patient | ID 101 again | Duplicate ID | "already exists" message | Passed | No | None |
| 7 | Register Patient | ID "abc" | Non-numeric ID | "Invalid ID" message | Passed | No | None |
| 8 | Register Patient | Severity 9 | Out-of-range value | "Invalid severity" message | Passed | No | None |
| 9 | View Record | ID 101 | Existing patient | Shows the record | (what you saw) | No | None |
| 10 | View Record | ID 999 | Patient not found | "No patient found" | (what you saw) | No | None |
| 11 | View Record | ID "abc" | Non-numeric ID | "Invalid ID" message | (what you saw) | No | None |
| 12 | Build | Pasted option 5 code | Duplicate block after paste | Build succeeds | CS1003 and CS1022 errors | Yes | Deleted the extra copy of the code (lines 96 to 110) |
| 13 | Editor | Opened Program.cs | Red errors CS0246 for Patient and CustomMap | No errors | Errors shown | Yes | File was unsaved and the error list was out of date. Pressed Ctrl + S and ran dotnet build |
| 14 | CustomStack Push | Register a patient, then view action log | Item stored after Push | Shows the patient | "Action log is empty" | Yes | Moved items[top] = item and top++ out of the if-block |
| 15 | Action Log | Choose option 4 with nothing registered | Stack underflow / empty | "The action log is empty." | Passed | No | None |
| 16 | Action Log | Register 101 and 102, view latest | Peek | Shows 102 | Passed | No | None |
| 17 | Action Log | Undo latest registration | Pop and Map.Remove | 102 removed, lookup says not found | Passed | No | None |
| 18 | Outpatient Queue | Register 201 (sev 4), 202 (sev 5), call next | FIFO order | 201 first | (what you saw) | (Yes/No) | (fix if any) |
| 19 | Priority Queue | Register 301 (sev 3), 302 (sev 1), 303 (sev 2) | Priority order | 302, 303, 301 | (what you saw) | (Yes/No) | (fix if any) |
| 20 | Priority Queue | Option 2 with nobody waiting | Underflow / empty | "The emergency queue is empty." | (what you saw) | (Yes/No) | (fix if any) |
| 21 | Set | Add L1 to Ward A twice | Duplicate rejected | "Duplicate..." message | (what you saw) | (Yes/No) | (fix if any) |
| 22 | Set | Ward A {L1,L2,L3}, Ward B {L2,L3,L4}, option 3 | Union / Intersection / Difference | {L1..L4}, {L2,L3}, {L1} | (what you saw) | (Yes/No) | (fix if any) |