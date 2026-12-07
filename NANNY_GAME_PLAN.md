# Nanny Idle Game — Project Plan

> Working title: **Nanny Tycoon** (placeholder — search the Play Store before choosing the final name)
> Genre: Idle / tycoon (reference: *Eatventure*)
> Platform: Android (Google Play), free with ads + optional purchases
> Engine: Unity (C#)

---

## 1. Game Concept

A cute nanny starts babysitting in a tiny apartment and grows into a childcare empire.
She moves from **small houses to bigger ones**, then from **small cities to bigger cities**.
During limited-time **events**, she travels to **alien planets** and babysits alien babies.

**Feel:** cute, satisfying, colorful, constant small rewards. Repetitive but with a new twist in every house. Hard but never frustrating.

---

## 2. Structure (mapped from Eatventure)

| Eatventure | Nanny game |
|---|---|
| Restaurant | **House** — tiny apartment → family house → big villa |
| City / world | **City** — small town → bigger city → metropolis (3–5 houses each) |
| Cooking stations | **Care stations** — bottle 🍼, diaper table, bath 🛁, crib 😴, play mat 🧸, stroller walk |
| Customers | **Parents** drop off babies and pay when they pick up a happy baby |
| Managers | **Helpers** that automate a station — grandma, teen sitter, robot nanny |
| Chef items / outfits | **Clothing** for the nanny + **pets** (same system: chests, rarity, bonuses) |
| Events | **Alien planets** — limited-time maps with alien babies, own currency, exclusive rewards |

### Variety per house (keeps it "not too repetitive")
Each new house introduces one new thing:
- Twins (need two stations at once)
- Fussy baby (needs extra care, pays more)
- VIP baby (pays ×5)
- Night shift (crib-heavy house)
- New station type

---

## 3. Core Loops

| Loop | Time | What happens |
|---|---|---|
| **Short** | seconds | Babies get cared for, parents pay, coins fly into the counter. Tap to upgrade a station. |
| **Mid** | minutes | Unlock stations, hire helpers, complete goals ("Reach 500 happy babies/min"). |
| **Long** | hours–days | Finish a house → next house (resets progress). Clothing, pets, gems and permanent upgrades carry over. |

### Who does what: parents pay, babies make the work

Eatventure's customer both *creates* the work and *pays* for it. In a nanny game
those two jobs come apart naturally — and splitting them is the point.

| Thing | Role |
|---|---|
| **Parent** | Capacity and payout. Arrives, drops a baby into a free slot, comes back later and pays. |
| **Baby** | The work. Occupies a slot and emits needs over time. |
| **Need** | Bottle 🍼, diaper 🧷, bath 🛁, nap 😴 — plus **laundry**, which piles up from the diapers. |
| **Happiness** | Fills as needs are met in time, drains when one is ignored. |
| **Tip** | Paid on pickup, scaled by happiness. This is what makes "tips worth more" mean something. |

**The loop:** parent arrives → drops baby → baby emits needs → you or a helper
service them at stations → happiness fills → parent returns → pays base + tip.

That yields two independent pacing knobs instead of one:
- **Arrival rate** — how much work exists (upgradeable)
- **Need rate** — how fast work arrives per baby (fixed per baby type)

> **Don't make "poop spawns faster" an upgrade.** Upgrading the *amount* of work
> only pays off if servicing is instant, and it reads as a joke the player has to
> decode. Keep the rate lever on parents arriving.

---

## 4. "Juice" — Making It Satisfying

The feedback must feel bigger than the action. All of this is **code** (DOTween), so it works with placeholder art too:

- Coins burst and fly into the counter, number bounces
- Squash-and-stretch bounce on every tapped station
- Upgrade "ding" sound whose pitch rises on rapid upgrades
- Phone vibration (haptics) on upgrades and chest openings
- Progress bars everywhere, always close to full
- Big **"×2 SPEED!"** popups at milestones (station level 10, 25, 50, 100)
- Chests shake and glow in their rarity color before opening
- Happy baby reactions (hearts, giggles, sparkles)

---

## 5. Difficulty & Economy

Build the economy in a **spreadsheet before coding**.

> All tunable numbers live in `Assets/Resources/balance.json`, loaded by
> `BalanceConfig.cs`. Change balance there, not in C# — see section 19 for why
> this matters more than picking the right starting values.

- **Upgrade cost** grows exponentially: `cost = baseCost × growth^level`, growth ≈ **1.07–1.15**
- **Income** grows slower than cost → progression naturally slows
- **Milestone multipliers** (×2 at level 10/25/50/100) create sudden jumps = dopamine moments
- **Soft walls**: intentional slow points where the player waits, watches an ad, or spends gems
- **Target pacing:**
  - First house: ~15–20 minutes
  - Later houses: 1–3 hours + offline earnings
- **Offline earnings**: earn while away, capped (e.g. 2 h, upgradeable with gems)

---

## 6. Monetization

### Rewarded ads (main income — player chooses to watch)
- ×2 income for 4 hours (stackable up to a cap)
- Instant boost: skip 1–2 hours of earnings
- Double offline earnings on return
- Free chest every few hours
- Speed up a timer

### Interstitial ads (full-screen, not chosen)
- Rare. Only after the first 10–15 minutes. Never mid-action.

### In-app purchases
- "Remove ads"
- Small gem packs
- (Later) starter pack, event pass

---

## 7. Chests, Items & Rarity

- **Rarity tiers:** Common (grey) → Rare (blue) → Epic (purple) → Legendary (gold)
**Three item categories**, all sharing one rarity, duplicate and levelling system:

| Category | Worn/placed on | Example bonuses |
|---|---|---|
| **Clothing** | The nanny | +% income, faster care speed, longer offline cap |
| **Pets** | Follow the nanny | Passive: cat rocks the crib, dog entertains babies, parrot sings lullabies |
| **Housing tools** | The house itself | Faster washing machine, bigger bottle warmer, extra crib slot |

Housing tools are the category that touches the *house* rather than the nanny,
so they stack with house upgrades (section 20C) instead of competing with them.
- **Duplicates** level up the item you already own
- **Pity timer:** guaranteed Epic every X chests
- **Legal:** if chests can be bought with real money (even via gems), Google Play requires showing the **drop odds**

---

## 8. Gems & Permanent Upgrades

**Gem sources.** The main one is **milestones**: every ×2 a station reaches pays
1 diamond, so the diamond economy falls straight out of the level caps in section 20B.
Then: finishing a house (bonus), achievements, rewarded ads, daily login, events, purchases.

**Gem sinks — permanent upgrades (carry over forever).** Full checklist in section 20.
- Global income multiplier
- Tips worth more
- Tip jar capacity / auto-collect
- Parents arrive faster / walk faster
- Care station speed, helper speed
- Offline earnings cap and rate
- Starting cash in each new house
- Ad boost multiplier and duration
- Chest luck and extra chest slots

---

## 9. Events — Alien Planets

The nanny travels to a different planet for a limited time and babysits alien
babies. Events are where **items** come from, which is what makes them worth
returning for: the main game pays coins and diamonds, events pay gear.

- Limited time (e.g. 3–5 days), announced in advance
- Separate map with alien babies (three eyes, slime, floating, glowing)
- Own event currency, which does **not** carry over when the event ends
- Progress is separate from the main game — nothing you build here is kept

### Event milestones pay items

Instead of a cash goal, an event is a **milestone track**. Each milestone hands
over a concrete item rather than currency:

| Milestone | Typical reward |
|---|---|
| Early | Common/Rare clothing, event currency |
| Middle | A **pet**, or a **housing tool** |
| Late | Epic clothing, more housing tools |
| Final | The exclusive **Legendary** alien-themed item for that event |

Items use the same rarity, duplicate and levelling rules as chests (section 7),
so event gear slots into the collection the player already has.

### Difficulty selection

The player picks a difficulty when entering the event, and **harder tiers pay
better rewards**:

| Difficulty | Effect | Reward |
|---|---|---|
| Easy | Slower aliens, forgiving happiness drain | Base items, mostly Common/Rare |
| Normal | Standard pacing | Better odds, one guaranteed Epic |
| Hard | Faster needs, harsher drain, higher milestone thresholds | Legendary track, exclusive tool/pet |

Design rules that keep this from going wrong:
- **Let players change difficulty mid-event**, or a wrong pick early kills the whole event for them
- **Never gate the exclusive item behind Hard only** — make it slower on Easy, not impossible, or the event punishes newer players
- Difficulty must scale the *challenge*, not just multiply numbers, or Hard is simply a longer Easy
- Leaderboards are optional and later; milestone tracks work without them

### Why events matter commercially

They are the reason a finished player opens the app again, and the natural home
for an **event pass** (section 6). Plan on shipping one every 2–4 weeks once the
main game is stable — that cadence, not the content, is what retains players.

---

## 10. ⚠️ Google Play "Families" Warning

A cute game about babies may be seen as appealing to children, which triggers strict Families policy rules (heavily restricted ads).

- Set target audience to **13+** in Play Console
- Keep tone young-adult / tycoon, not toddler
- Don't market to kids

---

## 11. Tools & Setup Checklist

### Now
- [x] Unity Hub + Unity Editor (Personal, free)
- [ ] **Android Build Support** module (Unity Hub → Installs → Add modules), including **OpenJDK** and **Android SDK & NDK Tools**
- [x] Code editor — **JetBrains Rider** (`com.unity.ide.rider` installed)
- [x] GitHub repo cloned to `Documents/repos/Nanny-Inc` with a Unity .gitignore
- [x] Unity project created in the repo folder
- [ ] Android phone with **Developer Options + USB debugging** on
- [ ] **DOTween** (free, Unity Asset Store) — animations/juice
- [ ] **Android Logcat** package (Unity Package Manager) — error logs from phone
- [x] TextMeshPro — ships inside `com.unity.ugui` 2.6.0
- [x] **uGUI** `com.unity.ugui` 2.6.0 — was missing from the project; nothing UI could compile without it
- [x] **Input System** `com.unity.inputsystem` 1.20.0, backend switched off the deprecated Input Manager

**Android Studio is NOT needed.** Unity builds the Android app itself.

### Project settings
- [x] Portrait locked, reference resolution 1080 × 1920
- [x] Package name `com.sefzz.nannyinc` — **permanent once published**, Play keys the app on it forever
- [ ] Build format: **.aab** (Android App Bundle)
- [ ] Keystore created in Unity → **back it up safely** (losing it blocks updates)
- [ ] `companyName` is still `DefaultCompany` — it is part of the save file path, so changing it later orphans existing saves

> ⚠️ **URP is not installed.** The project was created from the URP template but
> its packages never downloaded, so it currently runs on the **Built-in Render
> Pipeline**. `Assets/Settings/` still holds orphaned URP assets. This does not
> affect the prototype (it is pure UI), but switching pipelines is cheap now and
> expensive once sprites and materials exist. **Decide before making art.**

### Before launch
- [ ] Google Play Console account ($25 one-time) + identity verification
- [ ] AdMob account (or Unity LevelPlay)
- [ ] GDPR consent popup (Google UMP) — required in the EU
- [ ] Privacy policy web page
- [ ] Google Play Games Services + Saved Games (cloud save)
- [ ] Firebase: Analytics, Crashlytics, Remote Config
- [ ] 12+ testers for the closed test

---

## 12. Who Does What

Solo project. This is the split between what gets written, what gets bought, and
what only you can do.

| Area | How |
|---|---|
| Programming | C# scripts: economy, save/load, offline earnings, upgrades, chests, ads, UI |
| Game design & economy | Design doc + balancing spreadsheet |
| Graphics | Prototype: emoji / colored shapes / Kenney.nl. Final: asset packs, Fiverr/ArtStation artist (~$500–3000), or AI image tools (hard to keep consistent) |
| Animation | Mostly code — tweens, simple 2-frame bobbing sprites, or Spine for characters |
| Sound | Free/cheap SFX packs + royalty-free music |
| Ads | AdMob / LevelPlay SDK integration + consent |
| Play Store | Accounts, forms, testing, upload |

---

## 13. Prototype Plan (no-brainer graphics)

**Goal:** prove it's fun before spending on art.

**Graphics:** colored rounded boxes, circles, and emoji (👩 🍼 👶 🛁 😴 🧸 🐱 🐶 🎁 💎 👽).

**Prototype scope** (live status — full detail in section 20):
- [x] Station upgrades + milestone ×2 boosts
- [x] Helpers (managers)
- [x] Save / load + offline earnings
- [x] Juice: flying coins, bounces, popups
- [x] Houses with level caps, completion, and diamonds from milestones
- [ ] 4–5 care stations (currently 3: bottle, diaper, bath)
- [ ] Parents arrive, drop baby, baby goes through stations, parent pays
- [ ] Fake "watch ad" button (3-second timer → reward)
- [ ] Chest opening with rarity (a few clothing items + pets)
- [ ] Diamonds are earned but cannot yet be **spent** — no permanent upgrade screen

> **Note on juice:** the prototype's animations are hand-rolled in `Update()`, not
> DOTween. DOTween is still worth adding for chained sequences (chest opening,
> milestone popups), but it is not a dependency today.

**Skip for prototype:** real ads, real art, events, multiple cities.

---

## 14. Publishing on Google Play

1. Create Play Console account ($25) + verify identity
2. Create app listing (name, description, screenshots, icon)
3. Fill in: content rating questionnaire, **Data Safety** form (ads collect data), ads declaration, target audience (13+), privacy policy URL
4. Upload **.aab** to a **closed testing** track
5. **New personal accounts:** at least **12 testers opted in for 14 consecutive days**
6. Apply for production access → launch

---

## 15. Roadmap

| Weeks | Milestone |
|---|---|
| 1–2 | Design doc + economy spreadsheet |
| 3–8 | Prototype: 1 house, placeholder art. Test if it's fun. |
| 9–14 | Real art, juice, chests, gems, ads, saving, offline earnings, cloud save, analytics, 2–3 houses |
| 15–16 | Closed test (12+ testers, 14 days), fix and balance |
| Launch | Then add a new house/city or alien event every 2–4 weeks |

Realistic total: **3–5 months part-time** for one person.

---

## 16. Revenue Expectations

**Formula:** `monthly revenue ≈ daily players × $0.05–0.20 × 30`

| Daily players | ≈ Per month |
|---|---|
| 100 | $60–600 (typical ~$240) |
| 1,000 | ~$2,400 |
| 10,000 | ~$24,000 |

- Keeping 100 daily players needs ~10–20 new installs per day
- AdMob pays out at ~$100 balance
- Google takes 15% of in-app purchases (first $1M/year)
- Paid user acquisition only works if player lifetime value > cost per install — test with $50–100 first
- Target retention before investing in marketing: **Day 1 ≈ 40%, Day 7 ≈ 15%**
- Free marketing: TikTok / YouTube Shorts of satisfying gameplay, Reddit

*Rough estimates, not financial advice.*

---

## 17. Backend & Online Services

Google Play only hosts the app and handles downloads and payments. **This game needs no server of its own.**

| Thing | Where it lives | Who handles it |
|---|---|---|
| App download & updates | Google Play | Google |
| Player progress (coins, gems, items) | On the phone + cloud save (see section 18) | Our code |
| Offline earnings | Calculated on the phone from the time the player left | Our code |
| Ads | AdMob servers | Google |
| Purchases | Google Play Billing | Google takes payment; our code gives the reward |

### Free services to add
- **Cloud save** — Google Play Games Services (section 18)
- **Analytics** — Firebase or Unity Analytics: retention, where players quit, ad views
- **Crash reports** — Firebase Crashlytics (+ Play Console vitals)
- **Remote Config** — Firebase: change balance/prices or start an alien event **without an app update**

### Still my job after launch
- Fix bugs and crashes, reply to reviews
- Keep up with Google's yearly **target Android version** requirement
- Keep privacy policy, Data Safety form and ad settings up to date
- **Back up the keystore** (lost keystore = no more updates)
- Clock cheating (changing phone time for offline earnings) — mostly harmless in single-player; add an online time check only if it hurts purchases

A real backend is only needed for leaderboards, trading, multiplayer, etc. — not planned.

---

## 18. Cloud Save (recover progress after reinstall)

**Requirement:** if a player deletes the game, reinstalling must restore their progress.

**Solution:** Google Play Games Services — **Saved Games** (free, tied to the player's Google account).

### Player experience
1. Install → signed in to Play Games automatically
2. Play → progress saved to their Google account in the background
3. Delete game / new phone → reinstall → signed in → **progress restored**

### How the code works
- **Save locally** often (every few seconds / on important actions) — protects against crashes
- **Upload to cloud** every few minutes and when the app is paused or closed
- **On startup:** load local and cloud saves, **keep the one with more progress** (total lifetime earnings, then newest timestamp) — also handles players with two phones
- **Not signed in?** Settings shows a "Cloud save – Sign in" button + a gentle reminder
- Save data format: one JSON object with a `saveVersion` number (so future updates can migrate old saves)

### Setup steps
1. Add the **Google Play Games plugin for Unity** (Google's GitHub)
2. Play Console → **Play Games Services** → set up for the app → enable **Saved Games**
3. Add the app's **SHA-1 fingerprints** (upload key + Play App Signing key) to the credentials
4. Update the **Data Safety** form (game progress stored in the cloud)

**When:** after the prototype, **before launch** (needs the $25 Play Console account). Adding it later would mean early players lose progress.

**Alternatives:** Firebase / Unity Cloud Save (still need a login — more work, same result). Android Auto Backup = extra safety net only, not reliable.

---

## 19. What the Finished Genre Looks Like

Static teardown of **Eatventure 1.54** (Unity IL2CPP, 163 MB). Read as a map of
where this genre ends up, not a target for version one.

> Mechanics and balance numbers are not copyrightable and studying a competitor
> is ordinary practice. Their art, audio and code **are** copyrighted and none of
> it belongs in this project.

### The single most important finding: their numbers are not in the app

The build ships `FirebaseRemoteConfig`, `ExperimentDefinition`, `ExperimentsConfig`
— and a named experiment called **`EasierRestaurantDifficultyExperimentBalancing`**.

Balance is fetched from a server and **A/B tested against live players**. They ship
several difficulty curves at once and keep whichever retains better.

**What follows from that:**
- There is no analytically correct cost curve. The market leader does not know it either — they measure it.
- Copying a competitor's constants is pointless even if you could extract them, because those constants are tuned to *their* players and content.
- Balance must be **data, not code**. Ours now lives in `Assets/Resources/balance.json`; the eventual upgrade is to fetch that same JSON from a server so a rebalance is a push, not a store update.
- Build the ability to change numbers *before* worrying which numbers are right.

### Systems confirmed present

| Area | Evidence in their build |
|---|---|
| Upgrade split | `AllItemProfitUpgrades`, `AddItemCookSpeedUpgrades` — profit and speed are **separate** tracks per station |
| Growth | `CalculateGeometricGrowthCapacity`, `CostReduction` |
| Prestige | `GetNextRestaurantPrice`, `BuyNextRestaurantButton`, `EnterNextRestaurant` |
| Save tiers | `FoodDeliverySavegameResetOnNewRestaurantSystem`, `GemsByAdsResetOnRestaurantEnterSystem` |
| Tips | `ChanceForCustomersToLeaveATip`, `AssignedTipSlot`, `BotTipAutoCollectSystem`, `CollectAllTips` |
| Ad boost | `AdBoostDurationMultiplier`, `AdBoostMultiplierMultiplier`, `AdBoostIsWorthMore` |
| Offline | `CalculateIdleCashProduction`, `CollectRewardedIdleCash`, `ApplyOfflineSavegameMigration` |
| House upgrades | `SubAreaUnlockUpgrade`, `TableCountUpgradeData` |
| Items | Pets with **merging** (`PetSelectedForMerge`), equipment levels, chests with bulk buy |
| Live ops | Achievement pass, event tiers and badges, discovery events, adventures, global leaderboard |

**Our permanent upgrade list (section 20E) matches theirs almost exactly** — ad boost
duration, ad boost multiplier, tips worth more, tip auto-collect. That list was
derived independently and lands on the same set, which is good evidence it is right.

### Where their design differs from ours — worth deciding on

1. **You *buy* the next restaurant** (`GetNextRestaurantPrice`). Progression is gated by a purchase, not purely by completing the place. We currently gate on "max everything". They may well use both; ours is a deliberate choice, not an oversight.
2. **Tips are probabilistic** — not every customer tips. That is a tuning lever, and it makes tip upgrades feel meaningful rather than being flat income.
3. **Station upgrades split into profit and speed.** We have one generic upgrade. Splitting doubles the decisions per station without doubling the content.
4. **Pets merge** rather than only levelling from duplicates.

### Scale warning

Their metadata file alone is 17 MB, with ~3,700 distinct live-ops symbols, built on
an ECS architecture by a funded studio over several years. The gap between this
prototype and that build is measured in years. Chasing the feature list before the
core loop is proven fun is the standard way a solo project dies.

---

## 20. Feature-Complete Checklist

Everything between the current prototype and a shippable game. Ordered so each
group unblocks the next — **saving comes first**, because "go to a new house" is
a save operation and offline earnings is a timestamp comparison.

### A. Saving (build this first)

The save splits into two tiers, and that split *is* the prestige design:

| Wiped when you start a new house | Kept forever |
|---|---|
| Coins | Diamonds |
| Station levels | Permanent upgrade levels |
| Helpers hired | Clothing, pets, chests |
| Babies in progress | House / city reached |
| Tip jar contents | Ad boost expiry, stats, settings |

- [ ] `SaveData` as one serializable class with an `int version` field — you *will* add fields later, and migrating without a version number is guesswork
- [ ] JSON via `JsonUtility` to `Application.persistentDataPath` — **not PlayerPrefs**, which is for settings, gives no atomicity and is the wrong tool for a save blob
- [ ] Atomic write: write a temp file, then replace it, so a crash mid-save can't corrupt the save
- [ ] Save on `OnApplicationPause(true)` — on Android this is the only reliable "app is closing" signal. **`OnApplicationQuit` is frequently never called.**
- [ ] Autosave every ~30 s, plus on every purchase and on house completion
- [ ] Store `lastSaveUtcTicks` in **UTC** — local time breaks across time zones and DST
- [ ] Keep `SaveData` a single blob so cloud save (section 18) can upload it unchanged

**Offline earnings:** `elapsed × income-per-second × offlineRate%`, clamped to the
cap. The device clock can be moved forward to farm this; single-player idle games
generally accept that, and server time (section 17) is the real fix later.

### B. Go to a new house (the prestige loop)

- [x] Completion = **max everything in the house**, not a cash target. Every station at its level cap *and* automated
- [ ] Extend completion to include house upgrades (section C) once they exist
- [x] Progress visible at all times in the header

**Level cap per house.** This is the real difficulty curve — the cap decides how
many ×2 milestones a station can reach, and therefore how many diamonds the house
pays out. Caps are set **per city**, so city 2 needs its own table.

| House | Cap | Milestones per station | Max multiplier | Diamonds (3 stations + bonus) |
|---|---|---|---|---|
| 1 Tiny Apartment | 25 | 2 | ×4 | 6 + 5 |
| 2 Family House | 50 | 3 | ×8 | 9 + 8 |
| 3 Big Villa | 150 | 5 | ×32 | 15 + 11 |
| 4 Townhouse | 150 | 5 | ×32 | 15 + 14 |
| 5 Country Estate | 250 | 7 | ×128 | 21 + 17 |

That is **121 diamonds** across the first city.
- [ ] "House complete!" screen with a diamond reward scaled to the house
- [ ] Reset run state, keep permanent state (see the table above)
- [ ] Apply the "starting cash" upgrade when entering the new house
- [ ] Each house raises base cost *and* base income, so the curve restarts higher
- [ ] Each house adds one twist (section 2): twins, fussy baby, VIP, night shift, or a new station
- [ ] Cities group 3–5 houses; finishing a city pays a bigger diamond bonus
- [ ] Can the player replay a finished house? **Decide early** — it changes the save shape

### C. House upgrades (bought with coins, reset each house)

A **third** upgrade tier, separate from station levels and from permanent diamond
upgrades. These are one-off purchases inside the current house, and they are part
of what "max everything" means — a house is not finished until these are bought too.

- [ ] Laundry ×2, then ×5 (output multipliers on a station or need type)
- [ ] Housemaids walk faster
- [ ] Extra housemaid
- [ ] Nanny walks faster
- [ ] Parents wait longer before leaving unhappy
- [ ] Tip jar fills faster
- [ ] One-off unlocks that introduce the house's twist (section 2)

**Three tiers, and they must stay distinct in the UI or players will conflate them:**

| Tier | Currency | Scope | Resets? |
|---|---|---|---|
| Station level | Coins | One station | Yes, each house |
| House upgrade | Coins | Whole house | Yes, each house |
| Permanent upgrade | Diamonds | Whole game | Never |

### D. Currencies and the diamond screen

- [ ] Diamonds: earn, store, spend
- [ ] Permanent upgrade screen — a grid, each entry showing level, effect and cost
- [ ] Diamond sources wired up: house completion, achievements, daily login, rewarded ads

### E. Permanent diamond upgrades

- [ ] Global income multiplier
- [ ] Tips worth more
- [ ] Tip jar capacity
- [ ] Tip jar auto-collect
- [ ] Parents arrive faster
- [ ] Parents walk faster
- [ ] Care station speed
- [ ] Helper speed
- [ ] Offline earnings cap (hours)
- [ ] Offline earnings rate (%)
- [ ] Starting cash in each new house
- [ ] Ad boost multiplier (×2 → ×3)
- [ ] Ad boost duration (4 h → longer)
- [ ] Chest luck / rarity odds
- [ ] Extra chest slot

### F. Systems those upgrades depend on

None of section D means anything until these exist:

- [ ] **Parents** as entities — arrive, walk, drop a baby, return, pay, leave
- [ ] **Babies** occupying slots and emitting needs over time
- [ ] **Happiness** meter per baby, feeding the tip
- [ ] **Tip jar** that fills and is tapped to collect
- [ ] **Laundry** as a need that accumulates from diapers, not per baby
- [ ] **Ad boost** — active timer, stacking rules, cap, visible countdown
- [ ] Milestone "×2 SPEED!" popups (section 4) — the prototype has the multiplier but not the moment

### G. Items and events

Events are the only source of items, so the item system has to exist first.
Both are **after** the main loop is stable — shipping an event on a shaky
economy just spreads the problem.

**Item system (prerequisite):**
- [ ] Item definitions with rarity: Common / Rare / Epic / Legendary
- [ ] Three categories: clothing (nanny), pets (follow her), housing tools (the house)
- [ ] Equip slots and a collection screen
- [ ] Duplicates level up an owned item
- [ ] Bonuses actually applied to income, care speed and offline cap
- [ ] Chests with a pity timer (guaranteed Epic every X)
- [ ] **Drop odds shown in-game** — Google Play requires it if chests are reachable with real money, even via diamonds

**Events:**
- [ ] Event map: alien planet, alien babies, separate from house progress
- [ ] Event currency that expires when the event ends
- [ ] Milestone track paying **items**, not cash — the reason to play
- [ ] Difficulty selection (Easy / Normal / Hard) with better rewards at higher tiers
- [ ] Difficulty changeable mid-event
- [ ] Exclusive Legendary reachable on every difficulty, just slower on Easy
- [ ] Event scheduling: start/end timestamps, announced in advance
- [ ] What happens to an event in progress when it ends mid-session
- [ ] Event pass (section 6) once the cadence is proven

### H. Already working in the prototype

- [x] Care stations with exponential upgrade costs and a per-house level cap
- [x] Milestone ladder at 10 / 25 / 50 / 100 / 150 / 200 / 250, each worth ×2 **and 1 diamond**
- [x] Helpers that automate a station
- [x] Hold-to-buy upgrades that accelerate while held
- [x] Saving: versioned, atomic, saves on pause/focus-loss/autosave
- [x] Offline earnings from helpers, 50% rate, 2 h cap, welcome-back popup
- [x] House completion (all stations maxed + automated) → diamonds → next house
- [x] Squash-and-stretch, colour flash, floating payouts, easing coin counter
- [x] All economy constants externalised to `Resources/balance.json` (tunable without recompiling)

---

## 21. Next Steps

1. Finish the setup checklist (section 11) — **Android Build Support is the long pole**
2. Get the prototype onto a real phone; judge tap feel with a thumb, not a mouse
3. Build the economy spreadsheet (section 5) — the prototype's numbers are placeholders
4. Build saving (20A), then the new-house loop (20B)
5. Then parents, babies and needs (20F)

