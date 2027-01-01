-- Luminarch: coin shop. A pack for 102 items. See Luminarch/COIN-SHOP.md
DELETE FROM `weenie` WHERE `class_Id` = 4500440;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500440, 'lum4500440-largebrownpack', 21, '2027-01-01 00:00:00') /* Container */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500440, 1, 512)
     , (4500440, 3, 21)
     , (4500440, 5, 15)
     , (4500440, 6, 102)
     , (4500440, 7, 0)
     , (4500440, 8, 200)
     , (4500440, 9, 0)
     , (4500440, 16, 56)
     , (4500440, 19, 65)
     , (4500440, 93, 1044)
     , (4500440, 96, 2000);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500440, 22, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500440, 39, 1.75)
     , (4500440, 54, 0.5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500440, 1, 'Large Brown Pack')
     , (4500440, 16, 'A roomy pack that holds 102 items.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500440, 1, 33554769)
     , (4500440, 3, 536870932)
     , (4500440, 6, 67111919)
     , (4500440, 7, 268435867)
     , (4500440, 8, 100670383)
     , (4500440, 22, 872415275);
