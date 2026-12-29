# GeoAssets — Runbook
العربية: [runbook-ar.md](runbook-ar.md) · Task T-21 · Version of 2026-12-29

> **Draft.** The steps are written from the code. They have not been tried on a clean machine yet. This note is removed after the trial.

This runbook is for the person who installs and runs a copy of the system. Follow the sections in order the first time. Later, open only the section you need. The system is a proof of concept: use synthetic data only.

**Every command runs in the folder `~/geoassets/deploy`**, unless the step says otherwise.

| Section | When |
|---|---|
| [1. What the machine needs](#1-what-the-machine-needs) to [6. Synthetic data](#6-synthetic-data) | First time |
| [7. The addresses and the certificate](#7-the-addresses-and-the-certificate) | First time, and when the network changes |
| [8. Stop and start](#8-stop-and-start) to [13. If something goes wrong](#13-if-something-goes-wrong) | When needed |

## 1. What the machine needs
| Item | Needed |
|---|---|
| System | Linux, 64-bit Intel or AMD. These steps are for Ubuntu 24.04 |
| Memory and disk | 4 GB of memory and 10 GB of free disk |
| Internet | For the installation and for updates. Not needed while the system runs |
| Ports | 8080 and 8443, not used by another program |
| Files | The code of the system, and the map file `ksa.pmtiles` (about 440 MB) |
| Rights | A user who may run `sudo` |

**Conditions for the people who use it**
- A current browser with **JavaScript allowed**. Without it, sign-in and the map do not work.
- A connection of **at least 10 Mbit/s** between the device and this machine. The target "a page opens within 3 seconds" is measured on such a connection. On a weak Wi-Fi the first opening of the map took about 6 seconds.
- Devices on the same network as the machine. The Docker ports are open to that whole network, even when the `ufw` firewall is on. Use a network you trust.

## 2. Prepare the machine
**2.1 Install Docker** from its [official source](https://docs.docker.com/engine/install/ubuntu/):

```bash
(
set -e
sudo apt update && sudo apt install -y ca-certificates curl git
sudo install -m 0755 -d /etc/apt/keyrings
sudo curl -fsSL --retry 5 --retry-all-errors https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
sudo chmod a+r /etc/apt/keyrings/docker.asc
echo "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.asc] https://download.docker.com/linux/ubuntu $(. /etc/os-release && echo "$VERSION_CODENAME") stable" | sudo tee /etc/apt/sources.list.d/docker.list > /dev/null
sudo apt update && sudo apt install -y docker-ce docker-ce-cli containerd.io docker-buildx-plugin docker-compose-plugin
sudo usermod -aG docker "$USER"
echo "Docker is installed"
)
```

The last line must be `Docker is installed`. If it is not, for example because the internet connection dropped, run the whole block again.

Sign out of the machine and in again. Then `docker compose version` must print a version. A user in the `docker` group has full control of the machine: add only its operators.

**2.2 Get the code:**

```bash
git clone https://github.com/Saeed096/GeoAssets.git ~/geoassets
cd ~/geoassets/deploy
```

**2.3 Put the map file in its place.** Copy `ksa.pmtiles` from the backup copy you were given. Change the first path to where your copy is:

```bash
cp /path/to/ksa.pmtiles basemap/ksa.pmtiles
chmod 644 basemap/ksa.pmtiles
ls -lh basemap/
```

The size shown must be `424M` (about 440 million bytes). No copy? [basemap/README.md](basemap/README.md) explains how to make the file.

**2.4 Set the address.** Find the address of this machine:

```bash
hostname -I
```

If it prints several, the first is normally the address of your network (the others belong to Docker). Take it, for example `192.168.1.20`. Write it in the settings file:

```bash
echo 'GEOASSETS_HOST=192.168.1.20' > .env
```

Several names or addresses are separated by `;` without spaces: `GEOASSETS_HOST=192.168.1.20;assets.example`. **The system opens only with these**, and with `localhost` and `127.0.0.1` on the machine itself.

If port 8080 or 8443 is in use, add the lines `HTTP_PORT=8081` or `HTTPS_PORT=9443` to the same file.

## 3. First start and the first administrator
**3.1 Write a one-time password** of 8 to 128 characters into a file. The command asks for it and does not show it:

```bash
sudo mkdir -p secrets && sudo chown "$USER" secrets && rm -f secrets/admin_password
read -rsp 'One-time password: ' P; echo
(umask 077; printf '%s' "$P" > secrets/admin_password); unset P
sudo chown 1654 secrets/admin_password
```

`1654` is the user inside the container that reads the file.

**3.2 Start the system.** The first time takes several minutes, because everything is downloaded and built:

```bash
docker compose up -d --build
docker compose ps
```

`db` must be `healthy` and `app` must be `Up`. `init` runs once and ends; that is normal.

**3.3 Sign in.** On the machine open `https://localhost:8443`, on another device `https://<address>:8443`. The browser warns about the certificate: see [section 7](#7-the-addresses-and-the-certificate). Sign in as `admin` with the one-time password. The system asks for a new password at once.

**3.4 Delete the password file.** The system does not need it any more:

```bash
rm -f secrets/admin_password
```

## 4. Keep two active administrators
Create a second administrator now: "Users", then "Create user", role "Administrator". Give it to a second person.

If one administrator forgets the password, the other one resets it on the "Users" page. The system never lets the last active administrator be deactivated, but it cannot help when that person forgets the password. Then you need section 5.

## 5. When no administrator can sign in
After 5 wrong passwords a username is blocked for up to 5 minutes, so wait first. If another administrator can sign in, use the "Users" page. Otherwise:

```bash
docker compose exec app dotnet GeoAssets.Web.dll recover --user admin
```

- It prints a new one-time password **once**, on this screen only. The system asks for a new one at the next sign-in.
- It reactivates the account and ends its open sessions.
- A name that does not exist becomes a new administrator. The name of a viewer is refused.
- The recovery is written in the security log, without the password.

## 6. Synthetic data
This loads 10,000 made-up assets and 50 accounts. Every asset name ends with «(تجريبي)» or "(Test)".

```bash
docker compose exec app dotnet GeoAssets.Web.dll load-synthetic-data
```

The 50 accounts are created **deactivated**. To sign in with them, give them one password. Load the data in this way instead:

```bash
read -rsp 'Password for the synthetic accounts: ' P; echo
printf '%s' "$P" | docker compose exec -T app sh -c 'umask 077; cat > /tmp/synthetic-password'; unset P
docker compose exec -e SyntheticData__PasswordFile=/tmp/synthetic-password app dotnet GeoAssets.Web.dll load-synthetic-data
docker compose exec app rm /tmp/synthetic-password
```

The accounts are `synthetic-admin-01` to `synthetic-admin-10` and `synthetic-viewer-01` to `synthetic-viewer-40`. Ten of them are administrators, so use a strong password. To deactivate them all again, run the first command.

## 7. The addresses and the certificate
The connection is encrypted. On the first start the system makes its own certificate for the addresses in `.env`, valid for 825 days. Browsers do not know it, so they show a warning.

**7.1 A computer that is used often: trust the certificate.** On the machine:

```bash
docker compose cp app:/run/geoassets-secrets/tls.crt geoassets.crt
openssl x509 -in geoassets.crt -noout -fingerprint -sha1
```

Copy `geoassets.crt` to the computer. On Windows, for Edge and Chrome:
1. Double-click the file. On the "Details" tab, "Thumbprint" must be the same as the number printed above. If it is not, stop: it is another file.
2. Choose "Install Certificate", "Current User", then "Place all certificates in the following store", and "Trusted Root Certification Authorities".
3. Close the browser completely and open it again.

This certificate can identify only this system. It cannot approve other sites. Remove it from the same store when the demo is over.

**7.2 A phone, or a computer used once: accept the warning.** Choose "Advanced", then "Continue". Phones normally refuse to install a certificate of this kind. The effect: the phone may download the map again at each visit.

**7.3 The machine gets a new address.** Change `GEOASSETS_HOST` in `.env`. Then make a new certificate and start again:

```bash
docker compose run --rm --no-deps --entrypoint rm init -f /secrets/tls.crt /secrets/tls.key
docker compose up -d --force-recreate
```

Computers that trusted the old certificate must trust the new one. If only phones and one-time computers are used, the certificate can stay as it is: change `.env` and run `docker compose up -d`.

**7.4 A certificate from your organization** needs no trust step on its devices. Put `tls.crt` (with the full chain) and `tls.key` (without a password) in a folder `~/new-cert`:

```bash
docker compose run --rm --no-deps -v "$HOME/new-cert:/new:ro" --entrypoint sh init -c 'cp /new/tls.crt /new/tls.key /secrets/'
docker compose up -d --force-recreate
```

Then delete the folder `~/new-cert`.

## 8. Stop and start
| What | Command |
|---|---|
| Stop | `docker compose stop` |
| Start | `docker compose up -d` |
| State | `docker compose ps` |

After a restart of the machine the system starts by itself, unless you had stopped it. Data, photos and open sessions stay.

**Never add `-v` to `docker compose down`:** it deletes all data, photos and keys.

## 9. Update to a new version
1. Make a backup ([section 10](#10-backup-and-restore)).
2. Get the new code and start it:

```bash
git pull
docker compose up -d --build
```

The database is updated by itself at the start. To go back, get the old code and restore the backup: an old version does not work with a newer database. The update replaces the container and its log, so save the log first if you need it ([section 12](#12-logs)).

## 10. Backup and restore
| Part | In the backup? |
|---|---|
| Database: assets, categories, accounts | Yes |
| Photos | Yes |
| Settings file `.env` | Yes |
| Map file | No. Keep one separate copy, it does not change |
| Certificate, database password, session keys | No. A new machine makes its own. Users only sign in again, and devices trust the new certificate |

**10.1 Backup.** The system stops for a moment, so that the database and the photos match:

```bash
B=~/geoassets-backup/$(date +%F-%H%M); (umask 077; mkdir -p "$B")
docker compose stop app
docker compose exec -T db pg_dump -U geoassets -Fc geoassets > "$B/database.dump"
docker compose run --rm --no-deps -T --entrypoint tar app -C /data -czf - photos > "$B/photos.tar.gz"
docker compose start app
cp .env "$B/settings.env"
```

**10.2 Check it every time:**

```bash
docker compose exec -T db pg_restore --list < "$B/database.dump" | grep -c 'TABLE DATA'
tar -tzf "$B/photos.tar.gz" | wc -l
ls -lh "$B"
```

The first two numbers must be more than 0. Write down the number of active assets on the dashboard. Copy the folder to another device, and keep it safe: it contains the accounts, with their passwords in protected form.

Make a backup before every update, and once a day while the system is in use.

**10.3 Restore.** **This deletes the present data.** On a new machine, first do sections 1 and 2 and `docker compose up -d --build`. Then set the folder of the backup and run:

```bash
B=~/geoassets-backup/2026-12-29-1500
docker compose exec -T db pg_restore --list < "$B/database.dump" > /dev/null && tar -tzf "$B/photos.tar.gz" > /dev/null && echo "backup is readable"
```

Continue only if it says "backup is readable":

```bash
docker compose stop app
docker compose exec -T db dropdb -U geoassets --force geoassets
docker compose exec -T db createdb -U geoassets geoassets
docker compose exec -T db pg_restore -U geoassets -d geoassets --exit-on-error < "$B/database.dump"
docker compose run --rm --no-deps -T --entrypoint sh app -c 'rm -f /data/photos/* && tar -C /data -xzf -' < "$B/photos.tar.gz"
docker compose start app
```

Sign in with an account from the backup. Compare the number on the dashboard with the one you wrote down, and open an asset that has a photo.

## 11. Back to fresh synthetic data
**11.1 Before each demo (quick).** Run the load command of [section 6](#6-synthetic-data) again. Synthetic assets that were changed or deleted come back as they were, with the same numbers. Assets, categories and accounts that you added by hand stay.

**11.2 Everything new.** **This deletes all assets, accounts and photos.** The certificate stays, so devices keep trusting it:

```bash
docker compose down
docker volume rm geoassets_db-data geoassets_photos geoassets_keys
```

Then do [section 3](#3-first-start-and-the-first-administrator), [4](#4-keep-two-active-administrators) and [6](#6-synthetic-data) again.

## 12. Logs
The logs are kept by Docker. No page of the system shows them. Each line of the app is JSON with Saudi time.

| What | Command |
|---|---|
| The last hour | `docker compose logs app --since 1h` |
| Follow live (Ctrl+C ends it) | `docker compose logs app -f` |
| Security: sign-ins, refusals, account changes | `docker compose logs app \| grep GeoAssets.Security` |
| Database, and the first preparation | `docker compose logs db`, `docker compose logs init` |
| Save to a file | `docker compose logs --no-color > ~/geoassets-log.txt` |

An update, a reset or `docker compose down` deletes the old log. The log holds usernames, so share it with care. It never holds passwords.

## 13. If something goes wrong
| What you see | Reason | What to do |
|---|---|---|
| "Bad Request - Invalid Hostname" | The address is not in `.env` | [Section 7.3](#7-the-addresses-and-the-certificate) |
| The first start or an update stops with `failed to do request`, `timeout` or `network is unreachable` | The internet connection dropped | Run the same command again. What was downloaded is kept |
| The start says that `init` failed | An entry of `GEOASSETS_HOST` is wrong | `docker compose logs init` names it |
| "port is already allocated" | Another program uses the port | Set other ports in `.env` (step 2.4) |
| Sign-in as `admin` is refused at the first start | The password file is missing, not readable, or too short | `docker compose logs app \| grep GeoAssets.Security` gives the reason. Do step 3.1 again, then `docker compose up -d --force-recreate app` |
| "Too many failed attempts" | 5 wrong passwords | Wait 5 minutes |
| The page opens, but the map says that a part did not load | The map file is missing or not readable | Step 2.3, then `docker compose restart app` |
| The phone does not open the page at all | Another network, or the network does not let devices see each other | Put both on the same network. Ask the owner of the network |
| On Windows with Docker Desktop, `https://localhost:8443` keeps loading | A known problem with IPv6 | Open `https://127.0.0.1:8443` |
| A general error page | An internal error | `docker compose logs app --since 10m` |
