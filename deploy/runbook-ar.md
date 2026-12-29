# جيو أصول (GeoAssets) — دليل التشغيل
English: [runbook-en.md](runbook-en.md) · المهمة T-21 · نسخة 2026-12-29

هذا الدليل لمن يثبّت نسخة من النظام ويشغّلها. في المرة الأولى اتبع الأقسام بالترتيب. بعد ذلك افتح القسم الذي تحتاج إليه فقط. النظام نموذج أولي: استخدم بيانات تجريبية فقط.

**كل الأوامر تُنفَّذ داخل المجلد `~/geoassets/deploy`** ما لم تذكر الخطوة غير ذلك.

| القسم | متى |
|---|---|
| من [1. ما يحتاج إليه الجهاز](#1-ما-يحتاج-إليه-الجهاز) إلى [6. البيانات التجريبية](#6-البيانات-التجريبية) | في المرة الأولى |
| [7. العناوين والشهادة](#7-العناوين-والشهادة) | في المرة الأولى، وعند تغيّر الشبكة |
| من [8. الإيقاف والتشغيل](#8-الإيقاف-والتشغيل) إلى [13. إذا حدثت مشكلة](#13-إذا-حدثت-مشكلة) | عند الحاجة |

## 1. ما يحتاج إليه الجهاز
| البند | المطلوب |
|---|---|
| نظام التشغيل | لينكس، بمعالج Intel أو AMD ‏64 بت. الخطوات مكتوبة لنظام Ubuntu 24.04 |
| الذاكرة والقرص | ذاكرة 4 جيجابايت، ومساحة خالية 10 جيجابايت. في التجربة استخدم النظام نحو 7 جيجابايت من القرص، و0.2 جيجابايت من الذاكرة بعد التشغيل |
| الإنترنت | للتثبيت والتحديث. لا يُحتاج إليه أثناء عمل النظام |
| المنافذ | 8080 و8443، ولا يستخدمهما برنامج آخر |
| الملفات | شيفرة النظام، وملف الخريطة `ksa.pmtiles` (نحو 440 ميجابايت) |
| الصلاحيات | مستخدم يملك صلاحية `sudo` |

**شروط لمن يستخدم النظام**
- متصفح حديث **يسمح بتشغيل JavaScript**. بدونها لا يعمل تسجيل الدخول ولا الخريطة.
- اتصال لا تقل سرعته عن **10 ميجابت في الثانية** بين جهاز المستخدم وهذا الجهاز. يُقاس هدف «فتح الصفحة خلال 3 ثوانٍ» على اتصال كهذا. وعلى شبكة Wi-Fi ضعيفة استغرق أول فتح للخريطة نحو 6 ثوانٍ.
- أن تكون الأجهزة على الشبكة نفسها. منافذ Docker مفتوحة لكل هذه الشبكة، حتى مع تشغيل جدار الحماية `ufw`. استخدم شبكة تثق بها.

## 2. تجهيز الجهاز
**2.1 ثبّت Docker** من [مصدره الرسمي](https://docs.docker.com/engine/install/ubuntu/):

```bash
(
set -e
sudo apt update && sudo apt install -y ca-certificates curl git
sudo install -m 0755 -d /etc/apt/keyrings
sudo curl -fsSL --retry 5 --retry-all-errors https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
sudo chmod a+r /etc/apt/keyrings/docker.asc
echo "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.asc] https://download.docker.com/linux/ubuntu $(. /etc/os-release && echo "$VERSION_CODENAME") stable" | sudo tee /etc/apt/sources.list.d/docker.list > /dev/null
sudo apt update && sudo apt install -y docker-ce docker-ce-cli containerd.io docker-buildx-plugin docker-compose-plugin
sudo usermod -aG docker "$USER"
echo "Docker is installed"
)
```

يجب أن يكون السطر الأخير `Docker is installed`. إن لم يظهر، بسبب انقطاع الإنترنت مثلًا، فنفّذ الأوامر كلها مرة أخرى.

سجّل خروجك من الجهاز ثم ادخل مرة أخرى. بعدها يجب أن يعرض الأمر `docker compose version` رقم الإصدار. من ينضم إلى مجموعة `docker` يتحكم في الجهاز كله، فلا تضف إليها إلا من يشغّل الجهاز.

**2.2 احصل على الشيفرة:**

```bash
git clone https://github.com/Saeed096/GeoAssets.git ~/geoassets
cd ~/geoassets/deploy
```

**2.3 ضع ملف الخريطة في مكانه.** انسخ `ksa.pmtiles` من النسخة الاحتياطية التي استلمتها. غيّر المسار الأول إلى مكان نسختك:

```bash
cp /path/to/ksa.pmtiles basemap/ksa.pmtiles
chmod 644 basemap/ksa.pmtiles
ls -lh basemap/
```

يجب أن يظهر الحجم `424M` (نحو 440 مليون بايت). إن لم تكن لديك نسخة، فطريقة إنشاء الملف في [basemap/README.md](basemap/README.md).

**2.4 حدّد العنوان.** اعرف عنوان هذا الجهاز:

```bash
hostname -I
```

إذا ظهرت عدة عناوين، فالأول عادةً هو عنوان شبكتك، والباقي يخص Docker. خذه، مثل `192.168.1.20`، واكتبه في ملف الإعدادات:

```bash
echo 'GEOASSETS_HOST=192.168.1.20' > .env
```

تُفصل الأسماء أو العناوين المتعددة بالعلامة `;` دون مسافات: `GEOASSETS_HOST=192.168.1.20;assets.example`. **لا يفتح النظام إلا بهذه العناوين**، وبـ `localhost` و`127.0.0.1` من الجهاز نفسه.

إذا كان المنفذ 8080 أو 8443 مستخدمًا، فأضف إلى الملف نفسه السطر `HTTP_PORT=8081` أو `HTTPS_PORT=9443`.

## 3. أول تشغيل ومدير النظام الأول
**3.1 اكتب كلمة مرور مؤقتة** من 8 إلى 128 حرفًا في ملف. يطلبها الأمر منك ولا يعرضها:

```bash
sudo mkdir -p secrets && sudo chown "$USER" secrets && rm -f secrets/admin_password
read -rsp 'One-time password: ' P; echo
(umask 077; printf '%s' "$P" > secrets/admin_password); unset P
sudo chown 1654 secrets/admin_password
```

الرقم `1654` هو المستخدم الذي يقرأ الملف داخل الحاوية.

**3.2 شغّل النظام.** تستغرق المرة الأولى من 5 إلى 30 دقيقة حسب سرعة الإنترنت، لأن كل شيء يُنزَّل ويُبنى:

```bash
docker compose up -d --build
docker compose ps
```

يجب أن تكون حالة `db` هي `healthy` وحالة `app` هي `Up`. أما `init` فيعمل مرة واحدة ثم ينتهي، وهذا طبيعي.

**3.3 سجّل الدخول.** افتح `https://localhost:8443` من الجهاز نفسه، أو `https://<العنوان>:8443` من جهاز آخر. يعرض المتصفح تحذيرًا عن الشهادة: راجع [القسم 7](#7-العناوين-والشهادة). ادخل باسم `admin` وكلمة المرور المؤقتة. يطلب النظام كلمة مرور جديدة فورًا.

**3.4 احذف ملف كلمة المرور.** لم يعد النظام يحتاج إليه:

```bash
rm -f secrets/admin_password
```

## 4. احتفظ بمديرين نشطين
أنشئ مديرًا ثانيًا الآن: «المستخدمون»، ثم «إنشاء مستخدم»، والدور «مدير النظام». سلّم الحساب لشخص آخر.

إذا نسي أحد المديرَين كلمة المرور، يعيد الآخر تعيينها من صفحة «المستخدمون». لا يسمح النظام بإيقاف آخر مدير نشط، لكنه لا يستطيع مساعدته إذا نسي كلمة المرور. عندها تحتاج إلى القسم 5.

## 5. إذا لم يستطع أي مدير الدخول
بعد 5 كلمات مرور خاطئة يُمنع اسم المستخدم مدة تصل إلى 5 دقائق، فانتظر أولًا. وإن كان مدير آخر يستطيع الدخول، فاستخدم صفحة «المستخدمون». وإلا:

```bash
docker compose exec app dotnet GeoAssets.Web.dll recover --user admin
```

- يعرض كلمة مرور مؤقتة جديدة **مرة واحدة**، على هذه الشاشة فقط. ويطلب النظام كلمة جديدة عند الدخول التالي.
- يعيد تفعيل الحساب وينهي جلساته المفتوحة.
- الاسم غير الموجود يصبح مديرًا جديدًا. ويُرفض اسم أي مشاهد.
- تُكتب العملية في سجل الأمان دون كلمة المرور.

## 6. البيانات التجريبية
يحمّل هذا الأمر 10,000 أصل غير حقيقي و50 حسابًا. ينتهي اسم كل أصل بـ «(تجريبي)» أو "(Test)".

```bash
docker compose exec app dotnet GeoAssets.Web.dll load-synthetic-data
```

تُنشأ الحسابات الخمسون **موقوفة**. للدخول بها أعطها كلمة مرور واحدة، بتحميل البيانات بهذه الطريقة بدلًا من السابقة:

```bash
read -rsp 'Password for the synthetic accounts: ' P; echo
printf '%s' "$P" | docker compose exec -T app sh -c 'umask 077; cat > /tmp/synthetic-password'; unset P
docker compose exec -e SyntheticData__PasswordFile=/tmp/synthetic-password app dotnet GeoAssets.Web.dll load-synthetic-data
docker compose exec app rm /tmp/synthetic-password
```

الحسابات من `synthetic-admin-01` إلى `synthetic-admin-10`، ومن `synthetic-viewer-01` إلى `synthetic-viewer-40`. عشرة منها مديرون، فاستخدم كلمة مرور قوية. لإيقافها كلها مرة أخرى نفّذ الأمر الأول.

## 7. العناوين والشهادة
الاتصال مشفّر. في أول تشغيل ينشئ النظام شهادته بنفسه للعناوين المكتوبة في `.env`، ومدتها 825 يومًا. لا تعرفها المتصفحات، لذلك تعرض تحذيرًا.

**7.1 جهاز كمبيوتر يُستخدم كثيرًا: اجعل الشهادة موثوقة.** على جهاز النظام:

```bash
docker compose cp app:/run/geoassets-secrets/tls.crt geoassets.crt
openssl x509 -in geoassets.crt -noout -fingerprint -sha1
```

انقل `geoassets.crt` إلى جهاز الكمبيوتر. في Windows، لمتصفحي Edge وChrome:
1. انقر الملف مرتين. في تبويب "Details" يجب أن يطابق "Thumbprint" الرقم المعروض أعلاه. إن لم يطابقه فتوقف: هذا ملف آخر.
2. اختر "Install Certificate"، ثم "Current User"، ثم "Place all certificates in the following store"، ثم "Trusted Root Certification Authorities".
3. أغلق المتصفح تمامًا وافتحه من جديد.

هذه الشهادة تعرّف بهذا النظام فقط، ولا تعتمد مواقع أخرى. احذفها من المكان نفسه بعد انتهاء العرض.

**7.2 هاتف، أو جهاز يُستخدم مرة واحدة: اقبل التحذير.** اختر «متقدم» ثم «المتابعة». ترفض الهواتف عادةً تثبيت شهادة من هذا النوع. والأثر: قد ينزّل الهاتف الخريطة من جديد في كل زيارة.

**7.3 تغيّر عنوان الجهاز.** غيّر `GEOASSETS_HOST` في `.env`، ثم أنشئ شهادة جديدة وشغّل النظام من جديد:

```bash
docker compose run --rm --no-deps --entrypoint rm init -f /secrets/tls.crt /secrets/tls.key
docker compose up -d --force-recreate
```

الأجهزة التي وثقت بالشهادة القديمة يجب أن تثق بالجديدة. وإن كان الاستخدام من هواتف وأجهزة لمرة واحدة فقط، فيمكن إبقاء الشهادة: غيّر `.env` ونفّذ `docker compose up -d`.

**7.4 شهادة من جهتكم** لا تحتاج أجهزتها إلى خطوة الثقة. ضع `tls.crt` (مع سلسلة الشهادات كاملة) و`tls.key` (دون كلمة مرور) في مجلد `~/new-cert`:

```bash
docker compose run --rm --no-deps -v "$HOME/new-cert:/new:ro" --entrypoint sh init -c 'cp /new/tls.crt /new/tls.key /secrets/'
docker compose up -d --force-recreate
```

ثم احذف المجلد `~/new-cert`.

## 8. الإيقاف والتشغيل
| المطلوب | الأمر |
|---|---|
| إيقاف | `docker compose stop` |
| تشغيل | `docker compose up -d` |
| معرفة الحالة | `docker compose ps` |

بعد إعادة تشغيل الجهاز يعمل النظام وحده، إلا إذا كنت قد أوقفته. وتبقى البيانات والصور والجلسات المفتوحة.

**لا تضف `-v` إلى الأمر `docker compose down` أبدًا:** فهو يحذف كل البيانات والصور والمفاتيح.

## 9. التحديث إلى نسخة جديدة
1. خذ نسخة احتياطية ([القسم 10](#10-النسخ-الاحتياطي-والاستعادة)).
2. احصل على الشيفرة الجديدة وشغّلها:

```bash
git pull
docker compose up -d --build
```

تُحدَّث قاعدة البيانات وحدها عند التشغيل. وللرجوع إلى الوراء، استخدم الشيفرة القديمة واستعد النسخة الاحتياطية: النسخة القديمة لا تعمل مع قاعدة بيانات أحدث. يستبدل التحديث الحاوية وسجلها، فاحفظ السجل أولًا إن احتجت إليه ([القسم 12](#12-السجلات)).

## 10. النسخ الاحتياطي والاستعادة
| الجزء | هل يدخل في النسخة؟ |
|---|---|
| قاعدة البيانات: الأصول والتصنيفات والحسابات | نعم |
| الصور | نعم |
| ملف الإعدادات `.env` | نعم |
| ملف الخريطة | لا. احتفظ بنسخة واحدة منفصلة، فهو لا يتغير |
| الشهادة وكلمة مرور قاعدة البيانات ومفاتيح الجلسات | لا. ينشئها الجهاز الجديد بنفسه. يسجّل المستخدمون الدخول من جديد فقط، وتثق الأجهزة بالشهادة الجديدة |

**10.1 النسخ.** يتوقف النظام لحظات لكي تتطابق قاعدة البيانات مع الصور:

```bash
B=~/geoassets-backup/$(date +%F-%H%M); (umask 077; mkdir -p "$B")
docker compose stop app
docker compose exec -T db pg_dump -U geoassets -Fc geoassets > "$B/database.dump"
docker compose run --rm --no-deps -T --entrypoint tar app -C /data -czf - photos > "$B/photos.tar.gz"
docker compose start app
cp .env "$B/settings.env"
```

**10.2 تحقق منها في كل مرة:**

```bash
docker compose exec -T db pg_restore --list < "$B/database.dump" | grep -c 'TABLE DATA'
tar -tzf "$B/photos.tar.gz" | wc -l
ls -lh "$B"
```

يجب أن يكون الرقمان الأولان أكبر من صفر. سجّل عدد الأصول النشطة الظاهر في لوحة المؤشرات. انسخ المجلد إلى جهاز آخر واحفظه في مكان آمن: فيه الحسابات، وكلمات مرورها محفوظة بصورة محمية.

خذ نسخة قبل كل تحديث، ومرة كل يوم ما دام النظام مستخدمًا.

**10.3 الاستعادة.** **هذه الخطوة تحذف البيانات الحالية.** على جهاز جديد نفّذ أولًا القسمين 1 و2 ثم `docker compose up -d --build`. بعدها حدّد مجلد النسخة ونفّذ:

```bash
B=~/geoassets-backup/2026-12-29-1500
docker compose exec -T db pg_restore --list < "$B/database.dump" > /dev/null && tar -tzf "$B/photos.tar.gz" > /dev/null && echo "backup is readable"
```

لا تكمل إلا إذا ظهرت عبارة "backup is readable":

```bash
docker compose stop app
docker compose exec -T db dropdb -U geoassets --force geoassets
docker compose exec -T db createdb -U geoassets geoassets
docker compose exec -T db pg_restore -U geoassets -d geoassets --exit-on-error < "$B/database.dump"
docker compose run --rm --no-deps -T --entrypoint sh app -c 'rm -f /data/photos/* && tar -C /data -xzf -' < "$B/photos.tar.gz"
docker compose start app
```

سجّل الدخول بحساب من النسخة الاحتياطية. قارن العدد في لوحة المؤشرات بالعدد الذي سجّلته، وافتح أصلًا له صورة.

## 11. العودة إلى بيانات تجريبية جديدة
**11.1 قبل كل عرض (سريعة).** نفّذ أمر التحميل في [القسم 6](#6-البيانات-التجريبية) مرة أخرى. تعود الأصول التجريبية التي عُدّلت أو حُذفت كما كانت وبالأرقام نفسها. وتبقى الأصول والتصنيفات والحسابات التي أضفتها بنفسك.

**11.2 بداية جديدة بالكامل.** **هذه الخطوة تحذف كل الأصول والحسابات والصور.** تبقى الشهادة، فتستمر الأجهزة في الثقة بها:

```bash
docker compose down
docker volume rm geoassets_db-data geoassets_photos geoassets_keys
```

ثم نفّذ الأقسام [3](#3-أول-تشغيل-ومدير-النظام-الأول) و[4](#4-احتفظ-بمديرين-نشطين) و[6](#6-البيانات-التجريبية) من جديد.

## 12. السجلات
يحتفظ Docker بالسجلات، ولا تعرضها أي صفحة في النظام. كل سطر من سجل التطبيق بصيغة JSON وبتوقيت السعودية.

| المطلوب | الأمر |
|---|---|
| آخر ساعة | `docker compose logs app --since 1h` |
| متابعة مباشرة (تنتهي بـ Ctrl+C) | `docker compose logs app -f` |
| الأمان: الدخول والرفض وتغيير الحسابات | `docker compose logs app \| grep GeoAssets.Security` |
| قاعدة البيانات، والتجهيز الأول | `docker compose logs db` و`docker compose logs init` |
| الحفظ في ملف | `docker compose logs --no-color > ~/geoassets-log.txt` |

يُحذف السجل القديم عند التحديث، وعند البداية الجديدة، وعند تنفيذ `docker compose down`. يحتوي السجل على أسماء المستخدمين، فشاركه بحذر. ولا يحتوي على كلمات المرور أبدًا.

## 13. إذا حدثت مشكلة
| ما يظهر | السبب | الحل |
|---|---|---|
| "Bad Request - Invalid Hostname" | العنوان غير موجود في `.env` | [القسم 7.3](#7-العناوين-والشهادة) |
| توقف أول تشغيل أو التحديث برسالة `failed to do request` أو `timeout` أو `network is unreachable` | انقطع الإنترنت | نفّذ الأمر نفسه مرة أخرى. ما نُزّل يبقى محفوظًا |
| رسالة عند التشغيل بأن `init` فشل | قيمة خاطئة في `GEOASSETS_HOST` | يذكرها الأمر `docker compose logs init` |
| "port is already allocated" | برنامج آخر يستخدم المنفذ | حدّد منافذ أخرى في `.env` (الخطوة 2.4) |
| رفض الدخول باسم `admin` في أول تشغيل | ملف كلمة المرور غير موجود، أو لا يمكن قراءته، أو قصير | يعرض السبب الأمر `docker compose logs app \| grep GeoAssets.Security`. نفّذ الخطوة 3.1 من جديد، ثم `docker compose up -d --force-recreate app` |
| «محاولات خاطئة كثيرة» | 5 كلمات مرور خاطئة | انتظر 5 دقائق |
| تُفتح الصفحة، وتقول الخريطة إن جزءًا منها لم يُحمَّل | ملف الخريطة غير موجود أو لا يمكن قراءته | الخطوة 2.3 ثم `docker compose restart app` |
| الهاتف لا يفتح الصفحة أصلًا | شبكة مختلفة، أو شبكة تمنع الأجهزة من رؤية بعضها | صِل الجهازين بالشبكة نفسها، واسأل المسؤول عن الشبكة |
| في Windows مع Docker Desktop لا ينتهي تحميل `https://localhost:8443` | مشكلة معروفة مع IPv6 | افتح `https://127.0.0.1:8443` |
| صفحة خطأ عامة | خطأ داخلي | `docker compose logs app --since 10m` |
