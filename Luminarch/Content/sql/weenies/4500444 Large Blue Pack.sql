-- Luminarch: coin shop. A pack for 102 items. See Luminarch/COIN-SHOP.md
DELETE FROM `weenie` WHERE `class_Id` = 4500444;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500444, 'lum4500444-largebluepack', 21, '2027-01-01 00:00:00') /* Container */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500444, 1, 512)
     , (4500444, 3, 2)
     , (4500444, 5, 15)
     , (4500444, 6, 102)
     , (4500444, 7, 0)
     , (4500444, 8, 200)
     , (4500444, 9, 0)
     , (4500444, 16, 56)
     , (4500444, 19, 65)
     , (4500444, 93, 1044)
     , (4500444, 96, 2000);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500444, 22, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500444, 39, 1.75)
     , (4500444, 54, 0.5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500444, 1, 'Large Blue Pack')
     , (4500444, 16, 'A roomy pack that holds 102 items.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500444, 1, 33554769)
     , (4500444, 3, 536870932)
     , (4500444, 6, 67111919)
     , (4500444, 7, 268435867)
     , (4500444, 8, 100670387)
     , (4500444, 22, 872415275);
