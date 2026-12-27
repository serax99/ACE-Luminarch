-- Luminarch: lessons. What the Professor of Item Magic (53383) teaches, one lesson for each level of spells. See Luminarch/LESSONS.md

DELETE FROM `weenie` WHERE `class_Id` = 4500021;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500021, 'lum4500021-lessonitem1', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500021, 1, 8192) /* ItemType - Writable */
     , (4500021, 5, 0) /* EncumbranceVal */
     , (4500021, 16, 1) /* ItemUseable - No */
     , (4500021, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500021, 19, 2000) /* Value */
     , (4500021, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500021, 22, False) /* Inscribable */
     , (4500021, 51, True) /* VendorService */
     , (4500021, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500021, 1, 'Item Magic I') /* Name */
     , (4500021, 16, 'Teaches the 37 Item spells of level 1 as soon as you buy it. You need no skill in Item Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500021, 1, 0x02000155) /* Setup */
     , (4500021, 3, 0x20000014) /* SoundTable */
     , (4500021, 8, 0x06003435) /* Icon */
     , (4500021, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500021, 50, 0x06006C34) /* IconOverlay - 1 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500021, 1493, 2) /* Acid Bane I */
     , (4500021, 1499, 2) /* Acid Lure I */
     , (4500021, 37, 2) /* Blade Bane I */
     , (4500021, 38, 2) /* Blade Lure I */
     , (4500021, 35, 2) /* Aura of Blood Drinker Self I */
     , (4500021, 5990, 2) /* Aura of Blood Drinker Other I */
     , (4500021, 36, 2) /* Blood Loather I */
     , (4500021, 1511, 2) /* Bludgeon Bane I */
     , (4500021, 1505, 2) /* Bludgeon Lure I */
     , (4500021, 1487, 2) /* Brittlemail I */
     , (4500021, 1599, 2) /* Aura of Defender Self I */
     , (4500021, 5999, 2) /* Aura of Defender Other I */
     , (4500021, 1547, 2) /* Flame Bane I */
     , (4500021, 1541, 2) /* Flame Lure I */
     , (4500021, 1523, 2) /* Frost Bane I */
     , (4500021, 1517, 2) /* Frost Lure I */
     , (4500021, 1587, 2) /* Aura of Heart Seeker Self I */
     , (4500021, 6007, 2) /* Aura of Heart Seeker Other I */
     , (4500021, 1469, 2) /* Hermetic Void I */
     , (4500021, 51, 2) /* Impenetrability I */
     , (4500021, 50, 2) /* Leaden Weapon I */
     , (4500021, 1535, 2) /* Lightning Bane I */
     , (4500021, 1529, 2) /* Lightning Lure I */
     , (4500021, 1606, 2) /* Lure Blade I */
     , (4500021, 1569, 2) /* Piercing Bane I */
     , (4500021, 1563, 2) /* Piercing Lure I */
     , (4500021, 3253, 2) /* Aura of Spirit Drinker Self I */
     , (4500021, 6015, 2) /* Aura of Spirit Drinker Other I */
     , (4500021, 3260, 2) /* Spirit Loather I */
     , (4500021, 1575, 2) /* Strengthen Lock I */
     , (4500021, 49, 2) /* Aura of Swift Killer Self I */
     , (4500021, 6024, 2) /* Aura of Swift Killer Other I */
     , (4500021, 1475, 2) /* Aura of Hermetic Link Self I */
     , (4500021, 5982, 2) /* Aura of Hermetic Link Other I */
     , (4500021, 1593, 2) /* Turn Blade I */
     , (4500021, 1581, 2) /* Weaken Lock I */
     , (4500021, 1921, 2) /* Evaporate Item Magic */;

DELETE FROM `weenie` WHERE `class_Id` = 4500022;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500022, 'lum4500022-lessonitem2', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500022, 1, 8192) /* ItemType - Writable */
     , (4500022, 5, 0) /* EncumbranceVal */
     , (4500022, 16, 1) /* ItemUseable - No */
     , (4500022, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500022, 19, 10000) /* Value */
     , (4500022, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500022, 22, False) /* Inscribable */
     , (4500022, 51, True) /* VendorService */
     , (4500022, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500022, 1, 'Item Magic II') /* Name */
     , (4500022, 16, 'Teaches the 37 Item spells of level 2 as soon as you buy it. You need no skill in Item Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500022, 1, 0x02000155) /* Setup */
     , (4500022, 3, 0x20000014) /* SoundTable */
     , (4500022, 8, 0x06003435) /* Icon */
     , (4500022, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500022, 50, 0x06006C35) /* IconOverlay - 2 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500022, 1494, 2) /* Acid Bane II */
     , (4500022, 1500, 2) /* Acid Lure II */
     , (4500022, 1558, 2) /* Blade Bane II */
     , (4500022, 1553, 2) /* Blade Lure II */
     , (4500022, 1612, 2) /* Aura of Blood Drinker Self II */
     , (4500022, 5991, 2) /* Aura of Blood Drinker Other II */
     , (4500022, 1617, 2) /* Blood Loather II */
     , (4500022, 1512, 2) /* Bludgeon Bane II */
     , (4500022, 1506, 2) /* Bludgeon Lure II */
     , (4500022, 1488, 2) /* Brittlemail II */
     , (4500022, 1601, 2) /* Aura of Defender Self II */
     , (4500022, 6000, 2) /* Aura of Defender Other II */
     , (4500022, 1548, 2) /* Flame Bane II */
     , (4500022, 1542, 2) /* Flame Lure II */
     , (4500022, 1524, 2) /* Frost Bane II */
     , (4500022, 1518, 2) /* Frost Lure II */
     , (4500022, 1588, 2) /* Aura of Heart Seeker Self II */
     , (4500022, 6008, 2) /* Aura of Heart Seeker Other II */
     , (4500022, 1470, 2) /* Hermetic Void II */
     , (4500022, 1482, 2) /* Impenetrability II */
     , (4500022, 1629, 2) /* Leaden Weapon II */
     , (4500022, 1536, 2) /* Lightning Bane II */
     , (4500022, 1530, 2) /* Lightning Lure II */
     , (4500022, 1607, 2) /* Lure Blade II */
     , (4500022, 1570, 2) /* Piercing Bane II */
     , (4500022, 1564, 2) /* Piercing Lure II */
     , (4500022, 3254, 2) /* Aura of Spirit Drinker Self II */
     , (4500022, 6016, 2) /* Aura of Spirit Drinker Other II */
     , (4500022, 3261, 2) /* Spirit Loather II */
     , (4500022, 1576, 2) /* Strengthen Lock II */
     , (4500022, 1623, 2) /* Aura of Swift Killer Self II */
     , (4500022, 6025, 2) /* Aura of Swift Killer Other II */
     , (4500022, 1476, 2) /* Aura of Hermetic Link Self II */
     , (4500022, 5983, 2) /* Aura of Hermetic Link Other II */
     , (4500022, 1594, 2) /* Turn Blade II */
     , (4500022, 1582, 2) /* Weaken Lock II */
     , (4500022, 1927, 2) /* Extinguish Item Magic */;

DELETE FROM `weenie` WHERE `class_Id` = 4500023;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500023, 'lum4500023-lessonitem3', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500023, 1, 8192) /* ItemType - Writable */
     , (4500023, 5, 0) /* EncumbranceVal */
     , (4500023, 16, 1) /* ItemUseable - No */
     , (4500023, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500023, 19, 50000) /* Value */
     , (4500023, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500023, 22, False) /* Inscribable */
     , (4500023, 51, True) /* VendorService */
     , (4500023, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500023, 1, 'Item Magic III') /* Name */
     , (4500023, 16, 'Teaches the 45 Item spells of level 3 as soon as you buy it. You need no skill in Item Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500023, 1, 0x02000155) /* Setup */
     , (4500023, 3, 0x20000014) /* SoundTable */
     , (4500023, 8, 0x06003435) /* Icon */
     , (4500023, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500023, 50, 0x06006C36) /* IconOverlay - 3 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500023, 1495, 2) /* Acid Bane III */
     , (4500023, 1501, 2) /* Acid Lure III */
     , (4500023, 1559, 2) /* Blade Bane III */
     , (4500023, 1554, 2) /* Blade Lure III */
     , (4500023, 1613, 2) /* Aura of Blood Drinker Self III */
     , (4500023, 5992, 2) /* Aura of Blood Drinker Other III */
     , (4500023, 1618, 2) /* Blood Loather III */
     , (4500023, 1513, 2) /* Bludgeon Bane III */
     , (4500023, 1507, 2) /* Bludgeon Lure III */
     , (4500023, 1489, 2) /* Brittlemail III */
     , (4500023, 1602, 2) /* Aura of Defender Self III */
     , (4500023, 6001, 2) /* Aura of Defender Other III */
     , (4500023, 1549, 2) /* Flame Bane III */
     , (4500023, 1543, 2) /* Flame Lure III */
     , (4500023, 1525, 2) /* Frost Bane III */
     , (4500023, 1519, 2) /* Frost Lure III */
     , (4500023, 1589, 2) /* Aura of Heart Seeker Self III */
     , (4500023, 6009, 2) /* Aura of Heart Seeker Other III */
     , (4500023, 1471, 2) /* Hermetic Void III */
     , (4500023, 1483, 2) /* Impenetrability III */
     , (4500023, 1630, 2) /* Leaden Weapon III */
     , (4500023, 1537, 2) /* Lightning Bane III */
     , (4500023, 1531, 2) /* Lightning Lure III */
     , (4500023, 1608, 2) /* Lure Blade III */
     , (4500023, 1571, 2) /* Piercing Bane III */
     , (4500023, 1565, 2) /* Piercing Lure III */
     , (4500023, 3255, 2) /* Aura of Spirit Drinker Self III */
     , (4500023, 6017, 2) /* Aura of Spirit Drinker Other III */
     , (4500023, 3262, 2) /* Spirit Loather III */
     , (4500023, 1577, 2) /* Strengthen Lock III */
     , (4500023, 1624, 2) /* Aura of Swift Killer Self III */
     , (4500023, 6026, 2) /* Aura of Swift Killer Other III */
     , (4500023, 1477, 2) /* Aura of Hermetic Link Self III */
     , (4500023, 5984, 2) /* Aura of Hermetic Link Other III */
     , (4500023, 1595, 2) /* Turn Blade III */
     , (4500023, 1583, 2) /* Weaken Lock III */
     , (4500023, 1933, 2) /* Cleanse Item Magic */
     , (4500023, 1635, 2) /* Lifestone Recall */
     , (4500023, 1636, 2) /* Lifestone Sending */
     , (4500023, 2644, 2) /* Lifestone Tie */
     , (4500023, 2645, 2) /* Portal Recall */
     , (4500023, 47, 2) /* Primary Portal Tie */
     , (4500023, 2646, 2) /* Secondary Portal Tie */
     , (4500023, 48, 2) /* Primary Portal Recall */
     , (4500023, 2647, 2) /* Secondary Portal Recall */;

DELETE FROM `weenie` WHERE `class_Id` = 4500024;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500024, 'lum4500024-lessonitem4', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500024, 1, 8192) /* ItemType - Writable */
     , (4500024, 5, 0) /* EncumbranceVal */
     , (4500024, 16, 1) /* ItemUseable - No */
     , (4500024, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500024, 19, 200000) /* Value */
     , (4500024, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500024, 22, False) /* Inscribable */
     , (4500024, 51, True) /* VendorService */
     , (4500024, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500024, 1, 'Item Magic IV') /* Name */
     , (4500024, 16, 'Teaches the 39 Item spells of level 4 as soon as you buy it. You need no skill in Item Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500024, 1, 0x02000155) /* Setup */
     , (4500024, 3, 0x20000014) /* SoundTable */
     , (4500024, 8, 0x06003435) /* Icon */
     , (4500024, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500024, 50, 0x06006C37) /* IconOverlay - 4 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500024, 1496, 2) /* Acid Bane IV */
     , (4500024, 1502, 2) /* Acid Lure IV */
     , (4500024, 1560, 2) /* Blade Bane IV */
     , (4500024, 1555, 2) /* Blade Lure IV */
     , (4500024, 1614, 2) /* Aura of Blood Drinker Self IV */
     , (4500024, 5993, 2) /* Aura of Blood Drinker Other IV */
     , (4500024, 1619, 2) /* Blood Loather IV */
     , (4500024, 1514, 2) /* Bludgeon Bane IV */
     , (4500024, 1508, 2) /* Bludgeon Lure IV */
     , (4500024, 1490, 2) /* Brittlemail IV */
     , (4500024, 1603, 2) /* Aura of Defender Self IV */
     , (4500024, 6002, 2) /* Aura of Defender Other IV */
     , (4500024, 1550, 2) /* Flame Bane IV */
     , (4500024, 1544, 2) /* Flame Lure IV */
     , (4500024, 1526, 2) /* Frost Bane IV */
     , (4500024, 1520, 2) /* Frost Lure IV */
     , (4500024, 1590, 2) /* Aura of Heart Seeker Self IV */
     , (4500024, 6010, 2) /* Aura of Heart Seeker Other IV */
     , (4500024, 1472, 2) /* Hermetic Void IV */
     , (4500024, 1484, 2) /* Impenetrability IV */
     , (4500024, 1631, 2) /* Leaden Weapon IV */
     , (4500024, 1538, 2) /* Lightning Bane IV */
     , (4500024, 1532, 2) /* Lightning Lure IV */
     , (4500024, 1609, 2) /* Lure Blade IV */
     , (4500024, 1572, 2) /* Piercing Bane IV */
     , (4500024, 1566, 2) /* Piercing Lure IV */
     , (4500024, 3256, 2) /* Aura of Spirit Drinker Self IV */
     , (4500024, 6018, 2) /* Aura of Spirit Drinker Other IV */
     , (4500024, 3263, 2) /* Spirit Loather IV */
     , (4500024, 1578, 2) /* Strengthen Lock IV */
     , (4500024, 1625, 2) /* Aura of Swift Killer Self IV */
     , (4500024, 6027, 2) /* Aura of Swift Killer Other IV */
     , (4500024, 1478, 2) /* Aura of Hermetic Link Self IV */
     , (4500024, 5985, 2) /* Aura of Hermetic Link Other IV */
     , (4500024, 1596, 2) /* Turn Blade IV */
     , (4500024, 1584, 2) /* Weaken Lock IV */
     , (4500024, 1939, 2) /* Devour Item Magic */
     , (4500024, 157, 2) /* Summon Primary Portal I */
     , (4500024, 2648, 2) /* Summon Secondary Portal I */;

DELETE FROM `weenie` WHERE `class_Id` = 4500025;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500025, 'lum4500025-lessonitem5', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500025, 1, 8192) /* ItemType - Writable */
     , (4500025, 5, 0) /* EncumbranceVal */
     , (4500025, 16, 1) /* ItemUseable - No */
     , (4500025, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500025, 19, 400000) /* Value */
     , (4500025, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500025, 22, False) /* Inscribable */
     , (4500025, 51, True) /* VendorService */
     , (4500025, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500025, 1, 'Item Magic V') /* Name */
     , (4500025, 16, 'Teaches the 39 Item spells of level 5 as soon as you buy it. You need no skill in Item Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500025, 1, 0x02000155) /* Setup */
     , (4500025, 3, 0x20000014) /* SoundTable */
     , (4500025, 8, 0x06003435) /* Icon */
     , (4500025, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500025, 50, 0x06006C38) /* IconOverlay - 5 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500025, 1497, 2) /* Acid Bane V */
     , (4500025, 1503, 2) /* Acid Lure V */
     , (4500025, 1561, 2) /* Blade Bane V */
     , (4500025, 1556, 2) /* Blade Lure V */
     , (4500025, 1615, 2) /* Aura of Blood Drinker Self V */
     , (4500025, 5994, 2) /* Aura of Blood Drinker Other V */
     , (4500025, 1620, 2) /* Blood Loather V */
     , (4500025, 1515, 2) /* Bludgeon Bane V */
     , (4500025, 1509, 2) /* Bludgeon Lure V */
     , (4500025, 1491, 2) /* Brittlemail V */
     , (4500025, 1604, 2) /* Aura of Defender Self V */
     , (4500025, 6003, 2) /* Aura of Defender Other V */
     , (4500025, 1551, 2) /* Flame Bane V */
     , (4500025, 1545, 2) /* Flame Lure V */
     , (4500025, 1527, 2) /* Frost Bane V */
     , (4500025, 1521, 2) /* Frost Lure V */
     , (4500025, 1591, 2) /* Aura of Heart Seeker Self V */
     , (4500025, 6011, 2) /* Aura of Heart Seeker Other V */
     , (4500025, 1473, 2) /* Hermetic Void V */
     , (4500025, 1485, 2) /* Impenetrability V */
     , (4500025, 1632, 2) /* Leaden Weapon V */
     , (4500025, 1539, 2) /* Lightning Bane V */
     , (4500025, 1533, 2) /* Lightning Lure V */
     , (4500025, 1610, 2) /* Lure Blade V */
     , (4500025, 1573, 2) /* Piercing Bane V */
     , (4500025, 1567, 2) /* Piercing Lure V */
     , (4500025, 3257, 2) /* Aura of Spirit Drinker Self V */
     , (4500025, 6019, 2) /* Aura of Spirit Drinker Other V */
     , (4500025, 3264, 2) /* Spirit Loather V */
     , (4500025, 1579, 2) /* Strengthen Lock V */
     , (4500025, 1626, 2) /* Aura of Swift Killer Self V */
     , (4500025, 6028, 2) /* Aura of Swift Killer Other V */
     , (4500025, 1479, 2) /* Aura of Hermetic Link Self V */
     , (4500025, 5986, 2) /* Aura of Hermetic Link Other V */
     , (4500025, 1597, 2) /* Turn Blade V */
     , (4500025, 1585, 2) /* Weaken Lock V */
     , (4500025, 1945, 2) /* Purge Item Magic */
     , (4500025, 158, 2) /* Summon Primary Portal II */
     , (4500025, 2649, 2) /* Summon Secondary Portal II */;

DELETE FROM `weenie` WHERE `class_Id` = 4500026;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500026, 'lum4500026-lessonitem6', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500026, 1, 8192) /* ItemType - Writable */
     , (4500026, 5, 0) /* EncumbranceVal */
     , (4500026, 16, 1) /* ItemUseable - No */
     , (4500026, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500026, 19, 2000000) /* Value */
     , (4500026, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500026, 22, False) /* Inscribable */
     , (4500026, 51, True) /* VendorService */
     , (4500026, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500026, 1, 'Item Magic VI') /* Name */
     , (4500026, 16, 'Teaches the 39 Item spells of level 6 as soon as you buy it. You need no skill in Item Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500026, 1, 0x02000155) /* Setup */
     , (4500026, 3, 0x20000014) /* SoundTable */
     , (4500026, 8, 0x06003435) /* Icon */
     , (4500026, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500026, 50, 0x06006C39) /* IconOverlay - 6 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500026, 1498, 2) /* Acid Bane VI */
     , (4500026, 1504, 2) /* Acid Lure VI */
     , (4500026, 1562, 2) /* Blade Bane VI */
     , (4500026, 1557, 2) /* Blade Lure VI */
     , (4500026, 1616, 2) /* Aura of Blood Drinker Self VI */
     , (4500026, 5995, 2) /* Aura of Blood Drinker Other VI */
     , (4500026, 1621, 2) /* Blood Loather VI */
     , (4500026, 1516, 2) /* Bludgeon Bane VI */
     , (4500026, 1510, 2) /* Bludgeon Lure VI */
     , (4500026, 1492, 2) /* Brittlemail VI */
     , (4500026, 1605, 2) /* Aura of Defender Self VI */
     , (4500026, 6004, 2) /* Aura of Defender Other VI */
     , (4500026, 1552, 2) /* Flame Bane VI */
     , (4500026, 1546, 2) /* Flame Lure VI */
     , (4500026, 1528, 2) /* Frost Bane VI */
     , (4500026, 1522, 2) /* Frost Lure VI */
     , (4500026, 1592, 2) /* Aura of Heart Seeker Self VI */
     , (4500026, 6012, 2) /* Aura of Heart Seeker Other VI */
     , (4500026, 1474, 2) /* Hermetic Void VI */
     , (4500026, 1486, 2) /* Impenetrability VI */
     , (4500026, 1633, 2) /* Leaden Weapon VI */
     , (4500026, 1540, 2) /* Lightning Bane VI */
     , (4500026, 1534, 2) /* Lightning Lure VI */
     , (4500026, 1611, 2) /* Lure Blade VI */
     , (4500026, 1574, 2) /* Piercing Bane VI */
     , (4500026, 1568, 2) /* Piercing Lure VI */
     , (4500026, 3258, 2) /* Aura of Spirit Drinker Self VI */
     , (4500026, 6020, 2) /* Aura of Spirit Drinker Other VI */
     , (4500026, 3265, 2) /* Spirit Loather VI */
     , (4500026, 1580, 2) /* Strengthen Lock VI */
     , (4500026, 1627, 2) /* Aura of Swift Killer Self VI */
     , (4500026, 6029, 2) /* Aura of Swift Killer Other VI */
     , (4500026, 1480, 2) /* Aura of Hermetic Link Self VI */
     , (4500026, 5987, 2) /* Aura of Hermetic Link Other VI */
     , (4500026, 1598, 2) /* Turn Blade VI */
     , (4500026, 1586, 2) /* Weaken Lock VI */
     , (4500026, 1951, 2) /* Nullify Item Magic */
     , (4500026, 1637, 2) /* Summon Primary Portal III */
     , (4500026, 2650, 2) /* Summon Secondary Portal III */;

DELETE FROM `weenie` WHERE `class_Id` = 4500027;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500027, 'lum4500027-lessonitem7', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500027, 1, 8192) /* ItemType - Writable */
     , (4500027, 5, 0) /* EncumbranceVal */
     , (4500027, 16, 1) /* ItemUseable - No */
     , (4500027, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500027, 19, 4000000) /* Value */
     , (4500027, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500027, 22, False) /* Inscribable */
     , (4500027, 51, True) /* VendorService */
     , (4500027, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500027, 1, 'Item Magic VII') /* Name */
     , (4500027, 16, 'Teaches the 37 Item spells of level 7 as soon as you buy it. You need no skill in Item Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500027, 1, 0x02000155) /* Setup */
     , (4500027, 3, 0x20000014) /* SoundTable */
     , (4500027, 8, 0x06003435) /* Icon */
     , (4500027, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500027, 50, 0x06006C3A) /* IconOverlay - 7 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500027, 2092, 2) /* Olthoi's Bane */
     , (4500027, 2093, 2) /* Olthoi Bait */
     , (4500027, 2094, 2) /* Swordsman's Bane */
     , (4500027, 2095, 2) /* Swordsman Bait */
     , (4500027, 2096, 2) /* Aura of Infected Caress */
     , (4500027, 5996, 2) /* Aura of Blood Drinker Other VII */
     , (4500027, 2097, 2) /* Pacification */
     , (4500027, 2098, 2) /* Tusker's Bane */
     , (4500027, 2099, 2) /* Tusker Bait */
     , (4500027, 2100, 2) /* Tattercoat */
     , (4500027, 2101, 2) /* Aura of Cragstone's Will */
     , (4500027, 6005, 2) /* Aura of Defender Other VII */
     , (4500027, 2102, 2) /* Inferno's Bane */
     , (4500027, 2103, 2) /* Inferno Bait */
     , (4500027, 2104, 2) /* Gelidite's Bane */
     , (4500027, 2105, 2) /* Gelidite Bait */
     , (4500027, 2106, 2) /* Aura of Elysa's Sight */
     , (4500027, 6013, 2) /* Aura of Heart Seeker Other VII */
     , (4500027, 2107, 2) /* Cabalistic Ostracism */
     , (4500027, 2108, 2) /* Brogard's Defiance */
     , (4500027, 2109, 2) /* Lugian's Speed */
     , (4500027, 2110, 2) /* Astyrrian's Bane */
     , (4500027, 2111, 2) /* Astyrrian Bait */
     , (4500027, 2112, 2) /* Wi's Folly */
     , (4500027, 2113, 2) /* Archer's Bane */
     , (4500027, 2114, 2) /* Archer Bait */
     , (4500027, 3259, 2) /* Aura of Infected Spirit Caress */
     , (4500027, 6021, 2) /* Aura of Spirit Drinker Other VII */
     , (4500027, 3266, 2) /* Spirit Pacification */
     , (4500027, 2115, 2) /* Fortified Lock */
     , (4500027, 2116, 2) /* Aura of Atlan's Alacrity */
     , (4500027, 6030, 2) /* Aura of Swift Killer Other VII */
     , (4500027, 2117, 2) /* Aura of Mystic's Blessing */
     , (4500027, 5988, 2) /* Aura of Hermetic Link Other VII */
     , (4500027, 2118, 2) /* Clouded Motives */
     , (4500027, 2119, 2) /* Vagabond's Gift */
     , (4500027, 3190, 2) /* Eradicate Item Magic */;
