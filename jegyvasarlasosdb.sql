-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Gép: 127.0.0.1
-- Létrehozás ideje: 2026. Már 01. 23:28
-- Kiszolgáló verziója: 10.4.32-MariaDB
-- PHP verzió: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `jegyvasarlasosdb`
--

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `menetrend`
--

CREATE TABLE `menetrend` (
  `id` int(11) NOT NULL,
  `allomas` varchar(100) NOT NULL,
  `erkezes` time DEFAULT NULL,
  `indulas` time DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `menetrend`
--

INSERT INTO `menetrend` (`id`, `allomas`, `erkezes`, `indulas`) VALUES
(1, 'Miskolc-Tiszai', NULL, '07:48:00'),
(2, 'Felsőzsolca', '07:54:00', '07:54:00'),
(3, 'Onga', '07:59:00', '08:03:00'),
(4, 'Szikszó', '08:13:00', '08:13:00'),
(5, 'Halmaj', '08:20:00', '08:21:00'),
(6, 'Csobád', '08:25:00', '08:25:00'),
(7, 'Forró-Encs', '08:34:00', '08:37:00'),
(8, 'Novajidrány', '08:46:00', '08:47:00'),
(9, 'Hidasnémeti', '08:59:00', NULL);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `tickets`
--

CREATE TABLE `tickets` (
  `id` int(11) NOT NULL,
  `user_id` int(11) NOT NULL,
  `indulasi_allomas_id` int(11) NOT NULL,
  `erkezesi_allomas_id` int(11) NOT NULL,
  `vasarlas_datuma` timestamp NOT NULL DEFAULT current_timestamp(),
  `ar` decimal(10,2) NOT NULL,
  `user_nev` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `tickets`
--

INSERT INTO `tickets` (`id`, `user_id`, `indulasi_allomas_id`, `erkezesi_allomas_id`, `vasarlas_datuma`, `ar`, `user_nev`) VALUES
(0, 2, 2, 5, '2026-03-01 22:19:04', 517.50, 'Bence');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `users`
--

CREATE TABLE `users` (
  `id` int(11) NOT NULL,
  `nev` varchar(100) NOT NULL,
  `email` varchar(150) NOT NULL,
  `jelszo` varchar(255) NOT NULL,
  `letrehozas_datuma` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `users`
--

INSERT INTO `users` (`id`, `nev`, `email`, `jelszo`, `letrehozas_datuma`) VALUES
(1, 'teszt', 'teszt@gmail.com', 'Bence', '2026-03-01 17:48:27'),
(2, 'Bence', 'asd', 'asd', '2026-03-01 22:06:23');

--
-- Indexek a kiírt táblákhoz
--

--
-- A tábla indexei `menetrend`
--
ALTER TABLE `menetrend`
  ADD PRIMARY KEY (`id`);

--
-- A tábla indexei `tickets`
--
ALTER TABLE `tickets`
  ADD PRIMARY KEY (`id`),
  ADD KEY `fk_user` (`user_id`),
  ADD KEY `fk_indulas` (`indulasi_allomas_id`),
  ADD KEY `fk_erkezes` (`erkezesi_allomas_id`);

--
-- A tábla indexei `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `email` (`email`);

--
-- A kiírt táblák AUTO_INCREMENT értéke
--

--
-- AUTO_INCREMENT a táblához `users`
--
ALTER TABLE `users`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- Megkötések a kiírt táblákhoz
--

--
-- Megkötések a táblához `tickets`
--
ALTER TABLE `tickets`
  ADD CONSTRAINT `fk_erkezes` FOREIGN KEY (`erkezesi_allomas_id`) REFERENCES `menetrend` (`id`),
  ADD CONSTRAINT `fk_indulas` FOREIGN KEY (`indulasi_allomas_id`) REFERENCES `menetrend` (`id`),
  ADD CONSTRAINT `fk_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
