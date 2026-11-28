# Determinism check

- Seed 3, 200 Myr, ~20000 target vertices, dt 0.891 Myr
- Run A: 1 step per batch, 25.9 s. Run B: 37 steps per batch, 26.7 s.
- Samples compared: 6
- **Result: identical** (every sample's state hash matches)

| step | Myr | hash A | hash B |
|---|---|---|---|
| 0 | 0 | 4E6B63D231D04D26 | 4E6B63D231D04D26 |
| 56 | 50 | CE8ADA080BDD9290 | CE8ADA080BDD9290 |
| 112 | 100 | B9A86E486F578794 | B9A86E486F578794 |
| 168 | 150 | ADD441B6440B4FA5 | ADD441B6440B4FA5 |
| 224 | 200 | FC9BB13957EB1AD0 | FC9BB13957EB1AD0 |
| 225 | 201 | D0B9CFAA86DD2470 | D0B9CFAA86DD2470 |
