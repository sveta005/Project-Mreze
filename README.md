# Castle Defense – mrežni projekat

Server: WPF, UDP port 50000 (prijava), TCP port 50001 (igra).
Klijent: WPF, svoja UDP utičnica za zamjenu karata.

## Format poruka

Sve poruke su tekst (UTF-8). Dijelovi poruke se odvajaju sa `|`.
Karta se šalje kao `Naziv#Efekat`, a više karata se odvaja sa `;`.
Zone: `Suma`, `Strelac`, `Vitez`, `Macevalac`.

### UDP: prijava (klijent ↔ server)
| Smjer | Poruka | Primjer |
|---|---|---|
| K → S | `PRIJAVA` | `PRIJAVA` |
| S → K | `TCP|ip|port` | `TCP|127.0.0.1|50001` |

### TCP: igra (klijent ↔ server)
| Smjer | Poruka | Primjer |
|---|---|---|
| S → K | `KARTE|karta;karta;...` | `KARTE|Strelac (plava)#udara jednog protivnika u strelac zoni;...` |
| K → S | `IZBACUJEM|naziv` | `IZBACUJEM|Vitez (plava)` |
| K → S | `IGRAM|naziv|traka|zona|protivnik` | `IGRAM|Strelac (plava)|1|Strelac|0` |
| K → S | `IGRAM|Cigla+Malter|traka` | `IGRAM|Cigla+Malter|4` |
| K → S | `PRESKACEM` | `PRESKACEM` |
| K → S | `NEDOSTAJE|n` | `NEDOSTAJE|2` |
| S → K | `KRAJ|POBJEDA` ili `KRAJ|PORAZ` | `KRAJ|PORAZ` |

`traka` je broj trake (od 1), a `protivnik` je redni broj protivnika u zoni (od 0).

### UDP: zamjena karata (klijent ↔ klijent)
| Smjer | Poruka | Primjer |
|---|---|---|
| A → B | `ZAMJENA|karta` | `ZAMJENA|Vitez (zelena)#udara jednog protivnika u vitez zoni` |
| B → A | `ZAMJENA|karta` | `ZAMJENA|Mačevalac (plava)#udara jednog protivnika u mačevalac zoni` |

Dozvoljena je jedna zamjena po cijelom potezu (svih igrača).

## Podjela
- Svetislav: projekat `Server`, klasa `Traka`, Z4, Z6, Z7, Z8
- Marko: projekat `Klijent`, klase `Karta` i `Protivnik`, Z1, Z5