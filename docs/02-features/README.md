# 02 — Features

**Produces:** one file per feature, named `F-xx-short-name.md`.
**IDs:** `F-01`, `F-02`, … (never reused).
**Each feature states:** description, acceptance criteria, priority, source (business goal), rules (BR-xx / AX-x) and source questions (Q-xx).
**Exit:** feature list agreed by the user.

## Status
- Feature list **agreed by the user on 2026-12-11** (14 features, all priority Must).
- Cross-cutting approach agreed: **option C**. F-11 to F-14 hold the whole-system rules and checks. F-01 to F-10 each also carry their own language (BR-21, BR-22) and accessibility (AX-x) criteria.
- Coverage check: [coverage.md](coverage.md). Every in-scope requirement maps to at least one feature.
- Future proposals (FP-xx) are not features. They stay in [future-proposals.md](../01-business-analysis/future-proposals.md) until the client approves them.

## Features index
| ID | الميزة | Feature | Priority | Status | Roles | Main rules |
|---|---|---|---|---|---|---|
| [F-01](F-01-sign-in-and-access.md) | تسجيل الدخول والصلاحيات حسب الدور | Sign-in and role-based access | Must | Agreed | All | BR-1, BR-17, BR-18, BR-20 |
| [F-02](F-02-user-account-management.md) | إدارة حسابات المستخدمين | User-account management | Must | Agreed | Admin | BR-14 to BR-19 |
| [F-03](F-03-category-management.md) | إدارة التصنيفات | Category management | Must | Agreed | Admin | BR-7, BR-8, BR-23 |
| [F-04](F-04-register-asset.md) | تسجيل أصل جديد | Register an asset | Must | Agreed | Admin | BR-2, BR-3, BR-9, BR-12, BR-13 |
| [F-05](F-05-edit-asset.md) | تعديل أصل وتحديث حالته | Edit an asset and update its status | Must | Agreed | Admin | BR-2, BR-3, BR-6, BR-9, BR-12, BR-13 |
| [F-06](F-06-delete-asset.md) | حذف أصل (حذف منطقي) | Delete an asset (soft delete) | Must | Agreed | Admin | BR-5, BR-6 |
| [F-07](F-07-nearby-asset-warning.md) | تنبيه الأصول المتقاربة | Nearby-asset warning (10 m) | Must | Agreed | Admin | BR-4 |
| [F-08](F-08-asset-map-and-details.md) | خريطة الأصول وعرض التفاصيل | Asset map and asset details | Must | Agreed | All | BR-5, BR-6, BR-11, AX-3 |
| [F-09](F-09-asset-list-search-filters.md) | قائمة الأصول والبحث والتصفية | Asset list, search and filters | Must | Agreed | All | BR-5, BR-11, BR-23, BR-24 |
| [F-10](F-10-dashboard.md) | لوحة المؤشرات | Dashboard (three counts) | Must | Agreed | All | BR-10 |
| [F-11](F-11-bilingual-interface.md) | واجهة ثنائية اللغة | Bilingual interface | Must | Agreed | All | BR-21, BR-22 |
| [F-12](F-12-accessibility-and-devices.md) | سهولة الوصول على الحاسب والجوال | Accessibility on computers and phones | Must | Agreed | All | AX-1 to AX-7 |
| [F-13](F-13-security-and-technical-logs.md) | ممارسات الأمان الجيدة والسجلات التقنية | Security good practice and technical logs | Must | Agreed | All | BR-1, BR-18 |
| [F-14](F-14-performance-with-synthetic-data.md) | التحقق من الأداء ببيانات تجريبية | Performance check with synthetic data | Must | Agreed | Team | 3 s / 2 s targets |

**Criterion IDs:** every acceptance criterion carries a stable ID, written `**AC-nn**` in its feature and cited as `F-xx.AC-nn` (for example `F-09.AC-07`). IDs are never renumbered or reused; a new criterion takes the next free number ([D-020](../decisions/D-020-test-cases-and-numbered-criteria.md), added 2026-12-17: 196 criteria in F-01..F-14; 198 since CHG-03, 2026-12-28).

All features link to the business goal in [analysis.md §2](../01-business-analysis/analysis.md#2-problem-and-goals). No technology is assumed; the stack is decided in Design (D-001).
