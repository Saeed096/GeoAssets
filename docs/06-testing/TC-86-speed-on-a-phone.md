# TC-86 — Pages and search are fast enough on a real phone (done by the user)
Criteria: F-14.AC-04 (partial), F-14.AC-05 (partial), F-14.AC-06, F-14.AC-07, F-09.AC-15 (partial), F-10.AC-07 (partial) · Task: T-20 · Kind: Manual, by a person
Languages / devices: AR + EN · a real phone, the same one as T-05 if possible (Xiaomi Mi 10T Pro, Chrome)

Why partial: the computer half of these criteria is in TC-83 and TC-84.

The checklist is in Egyptian Arabic, because the user does it. The phone measures itself: a small proxy in front of the test copy adds a timer to the pages. The product has no test code (D-039).

## Steps and expected result
### قبل ما تبدأ
1. الموبايل والكمبيوتر على نفس الواي فاي، والأحسن شبكة 5 جيجا وانت قريب من الراوتر. الواي فاي الضعيف بيبوّظ النتيجة (D-032).
2. هات عنوان الكمبيوتر بالأمر ده، وخد رقم «IPv4 Address» بتاع الواي فاي:

```powershell
ipconfig
```

3. كلمة السر المؤقتة بتاعة النسخة التجريبية في ملف على الكمبيوتر، ومكانه في رسالة Claude.
4. وقت القياس الكمبيوتر يكون هادي: من غير تنزيل أو بناء.

### الخطوات
1. على الموبايل افتح Chrome، وبعدين **نافذة متصفح خفي** (Incognito).
2. افتح `https://<الرقم>:18445/sign-in`. هيظهر تحذير الشهادة، وده متوقع: «متقدم» وبعدين «المتابعة».
3. دوس «ابدأ القياس» تحت، واستنى من غير ما تلمس الشاشة.
4. لما يقولك سجّل دخول: الاسم `synthetic-admin-01` وكلمة السر المؤقتة.
5. سيب الشاشة مفتوحة حوالي 4 دقايق، والصفحات هتتقلب لوحدها.
6. لما يقول «انتهى القياس»، ابعت صورة من الشاشة ونوع الموبايل.

### المفروض يطلع
- الصفحات: 3 ثواني أو أقل. البحث: ثانيتين أو أقل.
- سرعة الواي فاي: 10 ميجابت أو أكتر. لو أقل، القياس يتعاد على شبكة أحسن، ومايتحسبش.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | — | Not run yet. Prepared only; a person must do it, and it waits for the user | — |
