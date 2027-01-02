-- Luminarch: a letter of Maelis Thorne. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500483;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500483, 'lum4500483-letter4500483', 8, '2027-01-02 00:00:00') /* Book */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500483, 1, 8192)
     , (4500483, 5, 5)
     , (4500483, 8, 5)
     , (4500483, 9, 0)
     , (4500483, 16, 8)
     , (4500483, 19, 0)
     , (4500483, 33, 0)
     , (4500483, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500483, 22, True)
     , (4500483, 69, True);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500483, 1, 'Maelis''s Letter')
     , (4500483, 16, 'The ink is still wet in places.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500483, 1, 33554773)
     , (4500483, 3, 536870932)
     , (4500483, 8, 100667503)
     , (4500483, 22, 872415275);

INSERT INTO `weenie_properties_book` (`object_Id`, `max_Num_Pages`, `max_Num_Chars_Per_Page`)
VALUES (4500483, 5, 1000);

INSERT INTO `weenie_properties_book_page_data` (`object_Id`, `page_Id`, `author_Id`, `author_Name`, `author_Account`, `ignore_Author`, `page_Text`)
VALUES (4500483, 0, 4294967295, 'Maelis Thorne', 'prewritten', True, 'Traveler,

My grandfather mapped every hole in Dereth that a person could crawl into. Most of those places have been forgotten. Lately, something has begun to remember them.

Look for the standing stones near each entrance. The way in is the smoke between them. What you find there is not quite the place that others know.')
     , (4500483, 1, 4294967295, 'Maelis Thorne', 'prewritten', True, 'DUNGEON MEI
36.9S 70.3E

The dead there used to wander. Now they stand in rows, facing the same wall, as if waiting for a name to be called. Someone is calling it.

New adventurers could silence him.')
     , (4500483, 2, 4294967295, 'Maelis Thorne', 'prewritten', True, 'RAMPAGE BLUFF
1.3S 84.9E

The tuskers have stopped fighting each other. I have studied them for eleven years, and nothing has frightened me more. They have chosen a king.

Send someone seasoned.')
     , (4500483, 3, 4294967295, 'Maelis Thorne', 'prewritten', True, 'THE TAINTED GROTTO
17.8S 50.6E

I sent three scouts. Only Tavik came back, and his shadow did not. It is still down there, and it has learned to hold a blade.

Only the strongest should go, and not out of pride.')
     , (4500483, 4, 4294967295, 'Maelis Thorne', 'prewritten', True, 'You need visit only one. Thin out whatever has gathered there, and the one who leads them will show himself.

He will leave something behind. Bring it to me in the Marketplace, and I will pay you from my grandfather''s purse. He would have liked you.

- Maelis');
