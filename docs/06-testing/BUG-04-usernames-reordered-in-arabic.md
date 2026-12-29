# BUG-04 — In Arabic, a username that starts with a digit is shown in the wrong order
Status: Open
Task: T-08 · Test case: TC-70 (step 4) · Decision: —
Severity: Major
Found: 2026-12-29, in the screenshots of the user screens (T-17)

## Steps to reproduce
1. As an administrator, create the user `0-t17-ar`.
2. In Arabic, open its edit page, or its "reset password" or "deactivate" dialog.

## Expected / Actual
- **Expected:** the username is shown as it was entered, `0-t17-ar`.
- **Actual:** it is shown as `t17-ar-0`: in the title and breadcrumb "تعديل المستخدم", in the titles of the reset, deactivate and reactivate dialogs, and in the messages after creating, saving, deactivating, reactivating and resetting. The list shows it correctly, because there it has `dir="auto"`. English is correct everywhere.

The same cause puts the hyphen of "synthetic-" on the wrong side in the Arabic message about reserved names.

**Why it matters:** a confirmation shows a name that is not the account's name, and an administrator may read it out or write it down for the user. The action itself is applied to the right account. Usernames that start with a letter and end with a letter or digit are not affected.

## Proposed fix
Not done here (T-17 only records).
- Isolate the name inside the sentence: `<bdi>` where the text is HTML, as `_DeleteDialog.cshtml` of the assets does, or the characters U+2068 and U+2069 around it where it is plain text.
- Files: `Features/Users/Edit.cshtml`, `_Breadcrumb.cshtml`, `_StateDialog.cshtml`, `_ResetDialog.cshtml`, `UserMessages.cs`, and `Users.UsernameReserved` in `SharedResource.ar.resx`.

## Verification
TC-70 step 4 again after the fix.
