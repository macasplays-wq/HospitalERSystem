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