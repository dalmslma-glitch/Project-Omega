extends Node

var world: Node3D
var hud_label: Label
var subtitle_label: Label
var language_button: Button
var mission_button: Button
var objective_index := 0
var language_index := 0
var mission_index := 0
var completed := false
var mission_nodes: Array[Node] = []

var languages := ["ar", "tr", "en"]
var language_names := ["العربية", "Türkçe", "English"]

var missions: Array[Dictionary] = [
	{
		"id": "SYR_DAMASCUS_01",
		"title": {"ar": "نداء من دمشق", "tr": "Şam'dan Çağrı", "en": "A Call from Damascus"},
		"objectives": {
			"ar": ["المهمة 1/3: توجه إلى نقطة المدنيين وأنقذهم", "المهمة 2/3: اعثر على ملف الفريق المفقود", "المهمة 3/3: عد إلى نقطة الإخلاء"],
			"tr": ["Görev 1/3: Sivillere ulaş ve onları kurtar", "Görev 2/3: Kayıp ekibin dosyasını bul", "Görev 3/3: Tahliye noktasına dön"],
			"en": ["Objective 1/3: Reach and rescue the civilians", "Objective 2/3: Find the missing team's dossier", "Objective 3/3: Return to the extraction point"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: أُنقذ المدنيون واستُعيد الملف وتم الإخلاء.", "tr": "Görev tamamlandı: Siviller kurtarıldı, dosya alındı ve tahliye tamamlandı.", "en": "Mission complete: civilians rescued, dossier recovered, and extraction completed."},
		"start": Vector3(0, 0.15, 8),
		"markers": [Vector3(0, 0, -16), Vector3(0, 0, -29), Vector3(0, 0, 23)]
	},
	{
		"id": "SYR_RURAL_DAMASCUS_01",
		"title": {"ar": "طريق الإغاثة", "tr": "Yardım Yolu", "en": "The Relief Route"},
		"objectives": {
			"ar": ["المهمة 1/3: أمّن قافلة الإغاثة عند مدخل البلدة", "المهمة 2/3: فعّل جهاز الاتصال فوق التلة", "المهمة 3/3: رافق القافلة إلى نقطة الإخلاء"],
			"tr": ["Görev 1/3: Kasaba girişindeki yardım konvoyunu güvene al", "Görev 2/3: Tepedeki telsizi etkinleştir", "Görev 3/3: Konvoyu tahliye noktasına götür"],
			"en": ["Objective 1/3: Secure the relief convoy at the town entrance", "Objective 2/3: Activate the radio on the hill", "Objective 3/3: Escort the convoy to extraction"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: أُمّنت القافلة وأُرسل نداء الاستغاثة ووصلت إلى الإخلاء.", "tr": "Görev tamamlandı: Konvoy güvene alındı, yardım çağrısı gönderildi ve tahliye tamamlandı.", "en": "Mission complete: the convoy is secure, the distress call is sent, and extraction is complete."},
		"start": Vector3(32, 0.15, 8),
		"markers": [Vector3(32, 0, -18), Vector3(48, 0, -36), Vector3(32, 0, 22)]
	},
	{
		"id": "SYR_ALEPPO_01",
		"title": {"ar": "أصداء حلب", "tr": "Halep'in Yankıları", "en": "Echoes of Aleppo"},
		"objectives": {
			"ar": ["المهمة 1/3: أمّن ممر السوق القديم", "المهمة 2/3: استعد سجل الاتصالات من مركز القيادة", "المهمة 3/3: توجه إلى منطقة الإخلاء الآمنة"],
			"tr": ["Görev 1/3: Eski çarşı geçidini güvene al", "Görev 2/3: Komuta merkezinden telsiz kayıtlarını al", "Görev 3/3: Güvenli tahliye bölgesine ulaş"],
			"en": ["Objective 1/3: Secure the Old Market passage", "Objective 2/3: Recover the radio log from the command post", "Objective 3/3: Reach the safe extraction zone"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: فُتح الممر واستُعيد سجل الاتصالات وتم الإخلاء.", "tr": "Görev tamamlandı: Geçit açıldı, telsiz kayıtları alındı ve tahliye tamamlandı.", "en": "Mission complete: the passage is secure, the radio log is recovered, and extraction is complete."},
		"start": Vector3(-48, 0.15, 8),
		"markers": [Vector3(-48, 0, -16), Vector3(-64, 0, -36), Vector3(-48, 0, 24)]
	},
	{
		"id": "SYR_HOMS_01",
		"title": {"ar": "نبض المدينة", "tr": "Şehrin Nabzı", "en": "Heartbeat of the City"},
		"objectives": {
			"ar": ["المهمة 1/3: ساعد الطاقم الطبي في الوصول إلى العيادة", "المهمة 2/3: استعد قائمة الإمدادات المفقودة", "المهمة 3/3: رافق فريق الإغاثة إلى نقطة الأمان"],
			"tr": ["Görev 1/3: Sağlık ekibinin kliniğe ulaşmasına yardım et", "Görev 2/3: Kayıp yardım malzemeleri listesini al", "Görev 3/3: Yardım ekibine güvenli noktaya kadar eşlik et"],
			"en": ["Objective 1/3: Help the medical team reach the clinic", "Objective 2/3: Recover the missing supply manifest", "Objective 3/3: Escort the relief team to the safe point"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: وصلت المساعدة الطبية واستُعيدت الإمدادات.", "tr": "Görev tamamlandı: Sağlık yardımı ulaştı ve malzemeler kurtarıldı.", "en": "Mission complete: medical aid arrived and supplies were recovered."},
		"start": Vector3(-90, 0.15, -80),
		"markers": [Vector3(-90, 0, -105), Vector3(-78, 0, -120), Vector3(-90, 0, -66)]
	},
	{
		"id": "SYR_HAMA_01",
		"title": {"ar": "على ضفاف العاصي", "tr": "Asi Kıyısında", "en": "By the Orontes"},
		"objectives": {
			"ar": ["المهمة 1/3: افتح ممراً آمناً قرب الجسر", "المهمة 2/3: أعد تشغيل محطة المياه", "المهمة 3/3: رافق فريق الإنقاذ إلى نقطة التجمع"],
			"tr": ["Görev 1/3: Köprü yakınında güvenli bir geçit aç", "Görev 2/3: Su istasyonunu yeniden çalıştır", "Görev 3/3: Kurtarma ekibine toplanma noktasına kadar eşlik et"],
			"en": ["Objective 1/3: Open a safe passage near the bridge", "Objective 2/3: Restore the water station", "Objective 3/3: Escort the rescue team to the assembly point"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: عاد الماء وأصبح الممر آمناً.", "tr": "Görev tamamlandı: Su yeniden sağlandı ve geçit güvenli.", "en": "Mission complete: water service is restored and the passage is safe."},
		"start": Vector3(-30, 0.15, -80),
		"markers": [Vector3(-30, 0, -105), Vector3(-18, 0, -120), Vector3(-30, 0, -66)]
	},
	{
		"id": "SYR_LATakia_01",
		"title": {"ar": "نداء الساحل", "tr": "Kıyı Çağrısı", "en": "Coastal Signal"},
		"objectives": {
			"ar": ["المهمة 1/3: اعثر على طاقم القارب العالق", "المهمة 2/3: فعّل منارة الإرشاد الساحلية", "المهمة 3/3: رافق الطاقم إلى المرفأ الآمن"],
			"tr": ["Görev 1/3: Mahsur kalan tekne mürettebatını bul", "Görev 2/3: Kıyı yönlendirme fenerini etkinleştir", "Görev 3/3: Mürettebata güvenli limana kadar eşlik et"],
			"en": ["Objective 1/3: Find the stranded boat crew", "Objective 2/3: Activate the coastal guidance beacon", "Objective 3/3: Escort the crew to the safe harbor"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: تم العثور على الطاقم ووصل إلى المرفأ.", "tr": "Görev tamamlandı: Mürettebat bulundu ve limana ulaştı.", "en": "Mission complete: the crew was found and reached the harbor."},
		"start": Vector3(30, 0.15, -80),
		"markers": [Vector3(30, 0, -105), Vector3(42, 0, -120), Vector3(30, 0, -66)]
	},
	{
		"id": "SYR_TARTUS_01",
		"title": {"ar": "مرفأ الأمل", "tr": "Umut Limanı", "en": "Harbor of Hope"},
		"objectives": {
			"ar": ["المهمة 1/3: اعثر على صناديق الإمدادات الطبية", "المهمة 2/3: أعد تشغيل اتصال المرفأ", "المهمة 3/3: رافق سفينة الإغاثة إلى الرصيف"],
			"tr": ["Görev 1/3: Tıbbi yardım sandıklarını bul", "Görev 2/3: Liman telsizini yeniden çalıştır", "Görev 3/3: Yardım gemisine iskeleye kadar eşlik et"],
			"en": ["Objective 1/3: Locate the medical supply crates", "Objective 2/3: Restore the harbor radio", "Objective 3/3: Guide the relief vessel to the pier"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: وصلت الإمدادات وعاد اتصال المرفأ.", "tr": "Görev tamamlandı: Yardım malzemeleri ulaştı ve liman iletişimi sağlandı.", "en": "Mission complete: supplies arrived and harbor communications are restored."},
		"start": Vector3(90, 0.15, -80),
		"markers": [Vector3(90, 0, -105), Vector3(102, 0, -120), Vector3(90, 0, -66)]
	},
	{
		"id": "SYR_IDLIB_01",
		"title": {"ar": "طريق البساتين", "tr": "Bahçeler Yolu", "en": "Orchard Route"},
		"objectives": {
			"ar": ["المهمة 1/3: اعثر على فريق الإغاثة المفقود", "المهمة 2/3: افتح الطريق بين البساتين", "المهمة 3/3: رافق القافلة إلى مركز المساعدة"],
			"tr": ["Görev 1/3: Kayıp yardım ekibini bul", "Görev 2/3: Meyve bahçeleri arasındaki yolu aç", "Görev 3/3: Konvoya yardım merkezine kadar eşlik et"],
			"en": ["Objective 1/3: Find the missing relief team", "Objective 2/3: Open the route through the orchards", "Objective 3/3: Escort the convoy to the aid center"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: عُثر على الفريق ووصلت القافلة.", "tr": "Görev tamamlandı: Ekip bulundu ve konvoy ulaştı.", "en": "Mission complete: the team was found and the convoy arrived."},
		"start": Vector3(-90, 0.15, 100),
		"markers": [Vector3(-90, 0, 75), Vector3(-78, 0, 60), Vector3(-90, 0, 114)]
	},
	{
		"id": "SYR_DEIR_EZ_ZOR_01",
		"title": {"ar": "عبور الفرات", "tr": "Fırat Geçişi", "en": "Across the Euphrates"},
		"objectives": {
			"ar": ["المهمة 1/3: اعثر على العائلات المنتظرة قرب النهر", "المهمة 2/3: فعّل إشارة نقطة العبور الآمنة", "المهمة 3/3: رافق العائلات إلى الضفة الآمنة"],
			"tr": ["Görev 1/3: Nehir yakınında bekleyen aileleri bul", "Görev 2/3: Güvenli geçiş noktasının sinyalini etkinleştir", "Görev 3/3: Ailelere güvenli kıyıya kadar eşlik et"],
			"en": ["Objective 1/3: Find the families waiting near the river", "Objective 2/3: Activate the safe-crossing signal", "Objective 3/3: Escort the families to the safe bank"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: وصلت العائلات إلى نقطة الأمان.", "tr": "Görev tamamlandı: Aileler güvenli noktaya ulaştı.", "en": "Mission complete: the families reached the safe point."},
		"start": Vector3(-30, 0.15, 100),
		"markers": [Vector3(-30, 0, 75), Vector3(-18, 0, 60), Vector3(-30, 0, 114)]
	},
	{
		"id": "SYR_RAQAA_01",
		"title": {"ar": "رسالة من النهر", "tr": "Nehirden Mesaj", "en": "Message from the River"},
		"objectives": {
			"ar": ["المهمة 1/3: استعد سجل محطة المياه", "المهمة 2/3: أعد تشغيل مضخة المياه", "المهمة 3/3: توجه إلى منطقة التجمع الآمنة"],
			"tr": ["Görev 1/3: Su istasyonunun kayıtlarını al", "Görev 2/3: Su pompasını yeniden çalıştır", "Görev 3/3: Güvenli toplanma alanına git"],
			"en": ["Objective 1/3: Recover the water station records", "Objective 2/3: Restart the water pump", "Objective 3/3: Reach the safe assembly area"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: عادت محطة المياه للعمل.", "tr": "Görev tamamlandı: Su istasyonu yeniden çalışıyor.", "en": "Mission complete: the water station is operational again."},
		"start": Vector3(30, 0.15, 100),
		"markers": [Vector3(30, 0, 75), Vector3(42, 0, 60), Vector3(30, 0, 114)]
	},
	{
		"id": "SYR_HASAKAH_01",
		"title": {"ar": "حقول الشمال", "tr": "Kuzey Tarlaları", "en": "Northern Fields"},
		"objectives": {
			"ar": ["المهمة 1/3: اعثر على محطة الحقول", "المهمة 2/3: أمّن صناديق الدواء", "المهمة 3/3: اتصل بفريق الإنقاذ وحدد نقطة الالتقاء"],
			"tr": ["Görev 1/3: Tarla istasyonunu bul", "Görev 2/3: İlaç sandıklarını güvene al", "Görev 3/3: Kurtarma ekibiyle iletişim kur ve buluşma noktasını belirle"],
			"en": ["Objective 1/3: Locate the field station", "Objective 2/3: Secure the medicine crates", "Objective 3/3: Contact the rescue team and set the rendezvous point"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: تم تأمين الدواء وتحديد نقطة الالتقاء.", "tr": "Görev tamamlandı: İlaçlar güvene alındı ve buluşma noktası belirlendi.", "en": "Mission complete: medicine is secured and the rendezvous point is set."},
		"start": Vector3(90, 0.15, 100),
		"markers": [Vector3(90, 0, 75), Vector3(102, 0, 60), Vector3(90, 0, 114)]
	},
	{
		"id": "SYR_DARAA_01",
		"title": {"ar": "بوابة الجنوب", "tr": "Güney Kapısı", "en": "Southern Gate"},
		"objectives": {
			"ar": ["المهمة 1/3: ساعد المدنيين في الوصول إلى العيادة", "المهمة 2/3: استعد بطارية جهاز الاتصال", "المهمة 3/3: توجه إلى نقطة الإخلاء"],
			"tr": ["Görev 1/3: Sivillerin kliniğe ulaşmasına yardım et", "Görev 2/3: Telsiz bataryasını al", "Görev 3/3: Tahliye noktasına git"],
			"en": ["Objective 1/3: Help civilians reach the clinic", "Objective 2/3: Recover the radio battery", "Objective 3/3: Proceed to the evacuation point"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: وصل المدنيون وأُعيد الاتصال.", "tr": "Görev tamamlandı: Siviller ulaştı ve iletişim yeniden kuruldu.", "en": "Mission complete: civilians arrived and communications were restored."},
		"start": Vector3(-90, 0.15, 10),
		"markers": [Vector3(-90, 0, -15), Vector3(-78, 0, -30), Vector3(-90, 0, 24)]
	},
	{
		"id": "SYR_SUWAYDA_01",
		"title": {"ar": "ظل الجبل", "tr": "Dağın Gölgesi", "en": "Mountain Shadow"},
		"objectives": {
			"ar": ["المهمة 1/3: اعثر على فريق المسح المفقود", "المهمة 2/3: فعّل محطة الاتصال الجبلية", "المهمة 3/3: عد بالفريق إلى القاعدة"],
			"tr": ["Görev 1/3: Kayıp araştırma ekibini bul", "Görev 2/3: Dağ iletişim istasyonunu etkinleştir", "Görev 3/3: Ekiple üsse dön"],
			"en": ["Objective 1/3: Find the missing survey team", "Objective 2/3: Activate the mountain relay", "Objective 3/3: Return to base with the team"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: عاد فريق المسح إلى القاعدة.", "tr": "Görev tamamlandı: Araştırma ekibi üsse döndü.", "en": "Mission complete: the survey team returned to base."},
		"start": Vector3(30, 0.15, 10),
		"markers": [Vector3(30, 0, -15), Vector3(42, 0, -30), Vector3(30, 0, 24)]
	},
	{
		"id": "SYR_QUNEITRA_01",
		"title": {"ar": "مرتفعات السلام", "tr": "Barış Tepeleri", "en": "Highland Signal"},
		"objectives": {
			"ar": ["المهمة 1/3: اعثر على فريق المراقبة", "المهمة 2/3: أصلح منارة الإشارة", "المهمة 3/3: رافق المدنيين إلى الملجأ الآمن"],
			"tr": ["Görev 1/3: Gözetleme ekibini bul", "Görev 2/3: Sinyal işaretini onar", "Görev 3/3: Sivillere güvenli sığınağa kadar eşlik et"],
			"en": ["Objective 1/3: Find the observation team", "Objective 2/3: Repair the signal beacon", "Objective 3/3: Escort civilians to the safe shelter"]
		},
		"voice": {"ar": "الصوت غير مسجل بعد — الترجمة مفعّلة", "tr": "Ses kaydı henüz yok — altyazılar etkin", "en": "Voice not recorded yet — subtitles active"},
		"complete": {"ar": "اكتملت المهمة: عادت الإشارة ووصل المدنيون إلى الملجأ.", "tr": "Görev tamamlandı: Sinyal geri geldi ve siviller sığınağa ulaştı.", "en": "Mission complete: the signal is restored and civilians reached shelter."},
		"start": Vector3(90, 0.15, 10),
		"markers": [Vector3(90, 0, -15), Vector3(102, 0, -30), Vector3(90, 0, 24)]
	}
]

func setup(target_world: Node3D) -> void:
	world = target_world
	_create_hud()
	_activate_mission(0)

func _create_hud() -> void:
	var layer := CanvasLayer.new()
	layer.name = "MissionHUD"
	world.add_child(layer)
	var panel := PanelContainer.new()
	panel.position = Vector2(18, 18)
	panel.custom_minimum_size = Vector2(560, 158)
	layer.add_child(panel)
	var column := VBoxContainer.new()
	panel.add_child(column)
	var header := HBoxContainer.new()
	column.add_child(header)
	var title := Label.new()
	title.text = "PROJECT OMEGA"
	title.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	header.add_child(title)
	mission_button = Button.new()
	mission_button.text = "المهمة التالية"
	mission_button.custom_minimum_size = Vector2(150, 42)
	mission_button.pressed.connect(_next_mission)
	header.add_child(mission_button)
	language_button = Button.new()
	language_button.custom_minimum_size = Vector2(110, 42)
	language_button.pressed.connect(_cycle_language)
	header.add_child(language_button)
	hud_label = Label.new()
	hud_label.name = "MissionObjective"
	hud_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	hud_label.add_theme_font_size_override("font_size", 19)
	hud_label.add_theme_color_override("font_color", Color(0.95, 0.98, 0.92))
	column.add_child(hud_label)
	subtitle_label = Label.new()
	subtitle_label.name = "MissionSubtitle"
	subtitle_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	subtitle_label.add_theme_font_size_override("font_size", 15)
	subtitle_label.add_theme_color_override("font_color", Color(0.95, 0.82, 0.48))
	column.add_child(subtitle_label)

func _cycle_language() -> void:
	language_index = (language_index + 1) % languages.size()
	_update_hud()

func _next_mission() -> void:
	_activate_mission((mission_index + 1) % missions.size())

func _activate_mission(index: int) -> void:
	mission_index = index
	objective_index = 0
	completed = false
	for node in mission_nodes:
		if is_instance_valid(node):
			node.queue_free()
	mission_nodes.clear()
	var mission: Dictionary = missions[mission_index]
	var markers: Array = mission["markers"]
	_create_marker("ObjectiveMarker1", markers[0], Color(0.2, 0.8, 0.55), 3.0, _on_first_objective)
	_create_marker("ObjectiveMarker2", markers[1], Color(0.95, 0.72, 0.18), 2.6, _on_second_objective)
	_create_marker("ExtractionMarker", markers[2], Color(0.25, 0.65, 1.0), 3.4, _on_extracted)
	var player := world.get_tree().get_first_node_in_group("player")
	if player != null:
		player.global_position = mission["start"]
		if player is CharacterBody3D:
			player.velocity = Vector3.ZERO
	_update_hud()

func _create_marker(marker_name: String, marker_position: Vector3, marker_color: Color, radius: float, callback: Callable) -> void:
	var area := Area3D.new()
	area.name = marker_name
	area.position = marker_position
	area.collision_layer = 0
	area.collision_mask = 1
	var collision := CollisionShape3D.new()
	var sphere := SphereShape3D.new()
	sphere.radius = radius
	collision.shape = sphere
	area.add_child(collision)
	area.body_entered.connect(callback)
	world.add_child(area)
	mission_nodes.append(area)
	var beacon := MeshInstance3D.new()
	beacon.name = marker_name + "_Beacon"
	var cylinder := CylinderMesh.new()
	cylinder.top_radius = 0.35
	cylinder.bottom_radius = 0.7
	cylinder.height = 2.2
	beacon.mesh = cylinder
	var material := StandardMaterial3D.new()
	material.albedo_color = marker_color
	material.emission_enabled = true
	material.emission = marker_color
	material.emission_energy_multiplier = 1.4
	beacon.material_override = material
	beacon.position = marker_position + Vector3(0, 1.1, 0)
	world.add_child(beacon)
	mission_nodes.append(beacon)

func _is_player(body: Node3D) -> bool:
	return body.is_in_group("player")

func _on_first_objective(body: Node3D) -> void:
	if objective_index == 0 and _is_player(body):
		objective_index = 1
		_update_hud()

func _on_second_objective(body: Node3D) -> void:
	if objective_index == 1 and _is_player(body):
		objective_index = 2
		_update_hud()

func _on_extracted(body: Node3D) -> void:
	if objective_index == 2 and _is_player(body) and not completed:
		completed = true
		objective_index = 3
		_update_hud()

func _update_hud() -> void:
	if hud_label == null:
		return
	var language: String = languages[language_index]
	var mission: Dictionary = missions[mission_index]
	language_button.text = language_names[language_index]
	mission_button.text = "المهمة التالية" if language == "ar" else ("Sonraki Görev" if language == "tr" else "Next Mission")
	var is_rtl := language == "ar"
	hud_label.text_direction = Control.TEXT_DIRECTION_RTL if is_rtl else Control.TEXT_DIRECTION_LTR
	subtitle_label.text_direction = Control.TEXT_DIRECTION_RTL if is_rtl else Control.TEXT_DIRECTION_LTR
	hud_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT if is_rtl else HORIZONTAL_ALIGNMENT_LEFT
	subtitle_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT if is_rtl else HORIZONTAL_ALIGNMENT_LEFT
	if completed:
		hud_label.text = mission["title"][language]
		subtitle_label.text = mission["complete"][language]
	else:
		hud_label.text = mission["title"][language] + "\n" + mission["objectives"][language][objective_index]
		subtitle_label.text = mission["voice"][language]
