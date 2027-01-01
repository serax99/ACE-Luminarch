-- Luminarch: coin shop. A pack for 102 items. See Luminarch/COIN-SHOP.md
DELETE FROM `weenie` WHERE `class_Id` = 4500446;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500446, 'lum4500446-largepurplepack', 21, '2027-01-01 00:00:00') /* Container */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500446, 1, 512)
     , (4500446, 3, 13)
     , (4500446, 5, 15)
     , (4500446, 6, 102)
     , (4500446, 7, 0)
     , (4500446, 8, 200)
     , (4500446, 9, 0)
     , (4500446, 16, 56)
     , (4500446, 19, 65)
     , (4500446, 93, 1044)
     , (4500446, 96, 2000);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500446, 22, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500446, 39, 1.75)
     , (4500446, 54, 0.5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500446, 1, 'Large Purple Pack')
     , (4500446, 16, 'A roomy pack that holds 102 items.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500446, 1, 33554769)
     , (4500446, 3, 536870932)
     , (4500446, 6, 67111919)
     , (4500446, 7, 268435867)
     , (4500446, 8, 100670389)
     , (4500446, 22, 872415275);
