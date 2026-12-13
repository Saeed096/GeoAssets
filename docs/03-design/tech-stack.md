# حزمة التقنيات — ملخص / Tech stack — summary
آخر تحديث / Last updated: 2026-12-13 · القرار / Decision: [D-001](../decisions/D-001-tech-stack.md) (Accepted) · الدفاع عن القرارات / How to defend them: [tech-stack-defense.md](tech-stack-defense.md)

## العربية
| الطبقة | الاختيار | لماذا (باختصار) | السجل |
|---|---|---|---|
| الخلفية | ASP.NET Core 10 (دعم طويل حتى 11/2028) | يترجم استعلام "على بُعد 10 م" إلى PostGIS بالأمتار دون كود إضافي، ومن مهارات الفريق. Spring Boot قريب جداً، والفيصل سهولة الربط المكاني. | [D-008](../decisions/D-008-backend.md) |
| الواجهة | صفحات تُرسم على الخادم (Razor Pages) مع NDS-vanilla كما هو | يعيد استخدام النماذج المعتمدة ومكوّنات كود المنصات مباشرة، مع العربية واتجاه اليمين لليسار وسهولة الوصول المدمجة. لا توجد مكتبة React أو Angular رسمية من DGA. | [D-009](../decisions/D-009-frontend.md) |
| قاعدة البيانات | PostgreSQL 18 + PostGIS | فحص "داخل المملكة" و"10 م" بدقة بالأمتار، ودوال تخدم المقترحات المستقبلية، وترخيص مفتوح. SQL Server قريب، والفيصل غنى الدوال المكانية وعدم وجود حد للذاكرة أو تكلفة ترخيص. | [D-010](../decisions/D-010-database.md) |
| الخرائط | MapLibre GL JS 6 + خريطة أساسية Protomaps مستضافة مع النظام | تجميع النقاط مدمج، ولا خدمة خارجية ولا مفتاح في المتصفح، ويمكن نقلها داخل المملكة كما هي. Leaflet وOpenLayers قريبان. | [D-011](../decisions/D-011-maps.md) |

**التشغيل:** حاويتان (التطبيق وPostGIS) على خادم Linux واحد.

**نقاط مفتوحة لقرارات لاحقة** (التفاصيل في D-001):
1. طريقة بناء ملفات NDS JS.
2. مصدر حدود المملكة: سؤال للعميل.
3. جودة الأسماء العربية والحدود في الخريطة الأساسية.
4. التحقق من استخدام الخريطة بلوحة المفاتيح.
5. مكان الاستضافة داخل المملكة عند التشغيل الفعلي.
6. معلومات لم تُتحقق من مصادرها الأصلية.

## English
| Layer | Choice | Why (short) | Record |
|---|---|---|---|
| Backend | ASP.NET Core 10 (LTS to 11/2028) | Translates the 10 m query to PostGIS in metres with no custom code. Within the team's skills. Spring Boot is very close; the tie-breaker is the spatial mapping. | [D-008](../decisions/D-008-backend.md) |
| Frontend | Server-rendered Razor Pages with NDS-vanilla as is | Reuses the approved prototypes and DGA components directly, with Arabic, RTL and accessibility built in. There is no official DGA React or Angular library. | [D-009](../decisions/D-009-frontend.md) |
| Database | PostgreSQL 18 + PostGIS | Exact inside-Kingdom and 10 m checks in metres, functions for the future proposals, open licence. SQL Server is close; the tie-breakers are richer spatial functions and no memory cap or licence cost. | [D-010](../decisions/D-010-database.md) |
| Maps | MapLibre GL JS 6 + self-hosted Protomaps basemap | Built-in clustering, no external service and no browser key, and it moves inside the Kingdom unchanged. Leaflet and OpenLayers are close. | [D-011](../decisions/D-011-maps.md) |

**Deployment:** two containers (the app and PostGIS) on one Linux machine.

**Open points for later decisions** (details in D-001):
1. How the NDS JS bundles are built.
2. Kingdom boundary source (a client question).
3. Basemap Arabic labels and borders.
4. Map keyboard check.
5. In-Kingdom hosting at go-live.
6. Facts not verified at the source.

## How the layers connect
```
Browser: Razor page + nds.css + NDS JS + map module (MapLibre)
   │  same search/filter parameters
   ├─► GET list   → paged HTML (NDS table)
   └─► GET points → GeoJSON → MapLibre clusters + status markers
ASP.NET Core 10 ── EF Core + Npgsql + NetTopologySuite ──► PostgreSQL 18 + PostGIS
   ST_DWithin(geography, 10 m)  ·  ST_Covers(Kingdom boundary)
Basemap: Kingdom .pmtiles file served by the same app
```
