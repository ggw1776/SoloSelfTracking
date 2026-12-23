# HOW TO INSTALL

1. Download the lastest release.
2. Unzip the release somewhere.
3. Launch the app with SoloSelfTracking.exe
4. Navigate to http://localhost:7730 in your browser.

The database file is saved in your AppData\\Local as tracking.db. If you wish to change to a different profile, change the database name in appsettings.json.
To change the port, update the ServerPort value in appsettings.json. If you don't know what that means, don't mess with it.

# WHAT DOES THIS EVEN DO

it's like a spreadsheet but better (hopefully)

1. Select your tracking module and configure whatever you're doing
2. copy/paste your drops onto the page
3. ????
4. (not) profit

# WHY?

I don't like spreadsheets!
Existing tools are focused on trade and track things like div/hour. This tool will be focused on tracking league activities in a way that makes sense for SSF play.

# CURRENT FEATURES

<img width="1485" height="1028" alt="image" src="https://github.com/user-attachments/assets/bf8375fe-f86f-4c26-ad60-a264d7c5309f" />

<img width="1488" height="1028" alt="image" src="https://github.com/user-attachments/assets/d0eebf12-0b26-46e6-9ad7-fa5fcf6755bd" />

- Tracking for boss kills, kill time, and drops
- Copy/paste handling to import drops from PoE into the tracker
- Control + Click on items to navigate to its PoE Wiki page
- Alt + Click on items to mark them as appearing but unselected (e.g. Heist curios uncollected)
- Configurable settings to hide or show trackers that you're interested in
- Client.txt monitor that reminds you to restock teleport scrolls, automatically starts timers for (most) boss areas, and automatically stops timers when you die/return to your hideout.
- Viscera/Fate Rush tracking (WIP)
- Anomaly Rush tracking (auto controls currently out of date as of 3.30)
- Simulacrum tracking, including tracking drops from each wave
- Tracking for: Sanctum, Lab, Heist, Incursion, Blight, Nightmare Maps, Bosses, Invitation Bosses, Uber Bosses
- Log for T0 Uniques
- Timelines to visualize bossing history
- Regex Storage
- Search widgets for poewiki and poedb
- PoE Ladder Integration to show missing uniques

# PLANNED FEATURES

Tracking modules for the following, roughly in this order

* ~~Simulacrum~~
* ~~whatever new cool league mechanics pop up~~
* ~~Incursion~~
* ~~non-uber bosses~~
* ~~heists~~
* ~~lab~~
* wombgift tracking
* ~~anomaly rushing tracking~~
* ~~T0 tracking~~
* general mapping strategy tracking
* ~~blight~~
* expedition
* shipping/mappers
* ~~sanctum (if I must)~~
* ~~syndicate tracker~~

Improved copy/paste functionality, including screenshot parsing for extra quick extraction using ethical machine learning algorithms TRUST

# CAN I USE THIS IF I'M NOT SSF

NO FUCK OFF

# GGG TERMS OF SERVICE CONCERNS

At time of writing, the app does not interact with the PoE Executable at all.
There is an optional feature to read the Client.txt file, but it is opt-in only and has no functionality that interacts with the game. GGG does not comment specifically on what is allowed from a third-party tool perspective other than misc comments in the ToS, but the app does not (and likely will not in the future) perform any actions that would violate ToS.

# HOW TO CONTRIBUTE

idk make a PR and I'll look at it

# AI USAGE DISCLOSURE

A local LLM was leveraged for code formatting (e.g. EBaseType), some light linting, the thread radial component, and CSS class creation. All mission-critical code was architected and written by a flesh-and-blood human. Contributors to this repository are encouraged to use LLM-generated code minimally and disclose LLM usage in pull requests.

OCR code is primarily LLM generated, but configured, architected, and finalized by a human.



# CREDITS

All Path of Exile related content, including item descriptions and images, and all divination card data, descriptions, flavour text, and artwork are the intellectual property of Grinding Gear Games. Copyright (c) Grinding Gear Games

Item drop (tink.mp3) sound - Copyright (c) Grinding Gear Games

https://github.com/PathOfBuildingCommunity/PathOfBuilding/ - Unique item definitions

https://favicon.io/favicon-generator/ - Favicon Designer

https://game-icons.net/ - Icons

Fonts: https://www.exljbris.com/fontin.html

Relaxing Short Music by TheoJT -- https://freesound.org/s/511437/ -- License: Attribution 4.0

Sound effects made with Strudel: https://codeberg.org/uzu/strudel

Images access: poewiki.net and https://github.com/pobredux/poe-art

Balloon Pop / Christmas cracker / Confetti Cannon by Breviceps -- https://freesound.org/s/458398/ -- License: Creative Commons 0

cheer 01.wav by tim.kahn -- https://freesound.org/s/337000/ -- License: Attribution 4.0

intro brass 01.wav by klankbeeld -- https://freesound.org/s/254644/ -- License: Attribution 4.0

Divination Card package from https://www.npmjs.com/package/@navali/poe1-divination-cards

Divination Card weights sourced from the above package: "Current weight refreshes use community estimates from Wraeclast Cards. Historical weights and retained boss metadata include contributions from @Nerdyjoe and the Prohibited Library community through empirical testing."

