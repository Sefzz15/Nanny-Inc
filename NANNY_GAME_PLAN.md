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
- **Clothing** (apron, sneakers, hat, gloves…) — bonuses like +% income, faster care speed
- **Pets** (cat rocks the crib, dog entertains babies, parrot sings lullabies…) — passive bonuses
- **Duplicates** level up the item you already own
- **Pity timer:** guaranteed Epic every X chests
- **Legal:** if chests can be bought with real money (even via gems), Google Play requires showing the **drop odds**

---

## 8. Gems & Permanent Upgrades

**Gem sources:** achievements, finishing houses, rewarded ads, daily login, events, purchases

**Gem sinks — permanent upgrades (carry over forever):**
- Global income multiplier
- Longer offline earnings cap
- Faster parents / baby arrival
- Starting cash in each new house
- Faster helpers
- Chests

---

## 9. Events — Alien Planets

- Limited time (e.g. 3–5 days)
- Separate map with alien babies (three eyes, slime, floating, glowing)
- Own event currency
- Exclusive alien-themed clothing and pets
- Leaderboard or milestone rewards (optional, later)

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
- [ ] Code editor — Visual Studio or VS Code
- [x] GitHub repo cloned to `Documents/repos/Nanny-Inc` with a Unity .gitignore
- [x] Unity project created in the repo folder
- [ ] Android phone with **Developer Options + USB debugging** on
- [ ] **DOTween** (free, Unity Asset Store) — animations/juice
- [ ] **Android Logcat** package (Unity Package Manager) — error logs from phone
- [ ] TextMeshPro (included with Unity)

**Android Studio is NOT needed.** Unity builds the Android app itself.

### Project settings
- 2D (URP) template
- Portrait orientation, reference resolution 1080 × 1920
- Build format: **.aab** (Android App Bundle)
- Keystore created in Unity → **back it up safely** (losing it blocks updates)

### Before launch
- [ ] Google Play Console account ($25 one-time) + identity verification
- [ ] AdMob account (or Unity LevelPlay)
- [ ] GDPR consent popup (Google UMP) — required in the EU
- [ ] Privacy policy web page
- [ ] Google Play Games Services + Saved Games (cloud save)
- [ ] Firebase: Analytics, Crashlytics, Remote Config
- [ ] 12+ testers for the closed test

---

## 12. Who Does What (solo + Claude)

| Area | Who | How |
|---|---|---|
| Programming | You + Claude | Claude writes the C# scripts (economy, save/load, offline earnings, upgrades, chests, ads, UI) |
| Game design & economy | You + Claude | Design doc + balancing spreadsheet |
| Graphics | You | Prototype: emoji / colored shapes / Kenney.nl. Final: asset packs, Fiverr/ArtStation artist (~$500–3000), or AI image tools (hard to keep consistent) |
| Animation | Mostly code | DOTween tweens; simple 2-frame bobbing sprites or Spine for characters |
| Sound | You | Free/cheap SFX packs + royalty-free music |
| Ads | You + Claude | AdMob / LevelPlay SDK integration + consent |
| Play Store | You | Accounts, forms, testing, upload |

**Tip:** connect your Unity project folder to Claude (desktop app → "Add folder") so scripts can be written straight into the project.

---

## 13. Prototype Plan (no-brainer graphics)

**Goal:** prove it's fun before spending on art.

**Graphics:** colored rounded boxes, circles, and emoji (👩 🍼 👶 🛁 😴 🧸 🐱 🐶 🎁 💎 👽).

**Prototype scope:**
- 1 house, 4–5 care stations
- Parents arrive, drop baby, baby goes through stations, parent pays
- Station upgrades + milestone ×2 boosts
- Helpers (managers)
- Fake "watch ad" button (3-second timer → reward)
- Chest opening with rarity (a few clothing items + pets)
- Gems + 3–4 permanent upgrades
- Save / load + offline earnings
- Juice: flying coins, bounces, popups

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

## 19. Next Steps

1. Finish the setup checklist (section 11)
2. Write the design doc: all stations, houses, cities, items, pets, events
3. Build the economy spreadsheet
4. Start the Unity prototype with Claude
