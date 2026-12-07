# Parc Auto — User Manual

This manual describes Parc Auto. The interface supports French and Arabic; names below use the French labels currently shown in the toolbar and navigation.

## Sign in

1. Open the application in your browser.
2. Enter your account email and password.
3. Select **Se connecter**.

The initial administrator email is `admin@template-app.local`. The person who prepared the database should provide the initial password. In Development only, the migrator uses `ChangeMe123!` if no seed password was configured. Change it before the app is shared.

After a successful sign-in, the app keeps a JWT access token in the current browser tab for authenticated API and live SignalR requests. Closing that tab clears the stored token. Locking the session clears its token; enter your password to authenticate again and resume. If the token expires, sign in again.

## Work with the fleet

### Dashboard

The fleet dashboard shows fleet utilization, available/rented/maintenance/inactive vehicles, contracts waiting for confirmation, returns due today or overdue, recent rentals, fleet alerts, and contract balances. Its fleet-mix chart uses the workspace theme colors. The “paid this month” amount is the total recorded on contracts whose rental start date falls this month; it is not a transaction-date total because individual payment dates are not stored yet. Dashboard sections and numbers follow the account’s permissions.

Use **Nouvelle location** to begin a contract. The return preview lists vehicles expected within seven days; choose **Tout voir** to open **Retours de véhicules**. That page sorts active contracts by expected return and counts overdue returns, returns due today, and returns due within seven days. Choose **Enregistrer le retour**, enter the return odometer, any extra charges, and payment received in one form, then confirm. The odometer cannot be lower than the departure reading. The `contracts.return` permission controls this action.

The database migrator adds demo data on first run: nine available vehicles and four clients, including license dates for demonstrating alerts. Their `.test` email addresses are examples. No contracts or fleet history are seeded. Re-running the migrator does not duplicate those examples or remove records you have added.

### Vehicles

1. Open **Véhicules** and select **Ajouter un véhicule**.
2. Enter a unique registration, make/model, year, category, powertrain details, seat count, daily price, purchase price, mileage, and availability.
3. Use the search box and status filter to locate a vehicle. Use **Exporter CSV** to save the current vehicle list.
4. Mark a vehicle **En entretien** or **Inactif** to keep it out of new rental selections. Vehicles linked to an active or draft contract cannot be deleted.

### Clients

1. Open **Clients** and select **Ajouter un client**.
2. Enter the client's name and phone, then add contact, identity, and driver-license details where available.
3. Check the license expiry before creating a rental. The alert list flags permits expiring within 30 days. Clients with contract history cannot be deleted.

### Rental contracts

1. Open **Contrats de location** and choose **Nouveau contrat**.
2. Select a client and an available vehicle; enter the rental period, departure mileage, daily price, deposit, charges, payment amount, and payment method.
3. Save as **Brouillon** while preparing the agreement or confirm the rental to mark it **En location**. The app rejects overlapping draft or active periods for the same vehicle.
4. On return, choose **Enregistrer le retour** or use **Retours de véhicules**. Enter the odometer, additional charges, and payment received in one form. The contract is completed and the vehicle becomes available again.
5. The displayed balance uses daily rate × rental days + charges − payments. The current implementation records deposits but does not yet model a separate deposit refund transaction.

### Fleet records

Open **Suivi de flotte** to record maintenance, insurance, and technical inspections. A maintenance item marked **En cours** moves the vehicle into maintenance status; completing or deleting its final in-progress item releases it according to its remaining contracts. Add due dates, amount, provider, policy/reference, status, and notes. The records store document references but do not attach invoice or policy files directly.

Use **Consommables** to configure a replacement interval for each vehicle by kilometers, months, or both. Record each replacement from that page or through the fleet form, selecting the standard consumable type and marking the operation completed. The next due reading and date are calculated from that replacement and shown in alerts.

Use **Carburant et kilométrage** to record fuel volume, cost, date, odometer, station, and whether the tank was filled completely. L/100 km is calculated between consecutive full tanks, including intervening partial fills. Historical odometer entries remain in the fuel history; the vehicle's current odometer only moves forward. The page also accepts manual mileage readings and can export the fuel list.

Open **Centre d’alertes** to review due and overdue permits, insurance, inspections, maintenance, consumables, and inactive vehicles. In **Couleurs / Paramètres**, fleet managers can set early warning days for expiring documents and maintenance, kilometer/month margins for consumables, and the inactivity period. Changes apply to the dashboard, reports, and alert center. Use **Journal des actions** to review recent fleet changes and contract returns/cancellations.

### Reports and permissions

Open **Rapports et alertes** to review upcoming and overdue items, payment balances, client/vehicle activity, and vehicle cost and utilization. The cost table includes purchase price, maintenance, consumables, insurance, and fuel, plus recorded revenue and net total; use its export button for CSV. Administrators can use **Rôles et accès** to grant separate view/create/edit/delete permissions for vehicles, clients, and contracts; contract return permission; and fleet view/manage permission. Existing role changes take effect on a user's next sign-in.

On refresh, the app verifies a saved token before showing the dashboard or sign-in screen. Signing out clears the browser token and returns to sign-in immediately.

## Navigate the workspace

Use the left navigation to open:

- **Dashboard** for the workspace overview.
- **Retours de véhicules** to prioritize due and overdue returns and close out an active rental.
- **Archive** for shared files and folders.
- **Couleurs** to adjust primary and secondary theme colors.
- **Utilisateurs** to add workspace accounts.
- **Rôles et accès** to define what each role can use.

Use the menu button in the toolbar to collapse or expand the sidebar. Select the globe button to switch between French and Arabic.

## Manage users and roles

1. Open **Utilisateurs** and choose the add-user action.
2. Enter the person’s name, email, and initial password.
3. Choose a role and save the account.
4. To change permissions, open **Rôles et accès**, select a role, adjust the permission checkboxes, and save.

Assign only the permissions each account needs. A user may need to sign out and back in for permission changes to appear in their current session.

## Use the archive

1. Open **Archive**.
2. Select **Importer un fichier** beside the archive search field to choose files from your device. If the button is disabled, ask an administrator to grant your role the archive create permission. Use **Nouveau dossier** to create a folder.
3. Select **Galerie** for image-focused browsing or **Fichiers** for the file collection.
4. Use the search field to find an item. Select an image to preview it; close the preview to return to the archive.
5. Select the share icon on an item you own, search for an active user with archive access, then choose that person from the results. Use **Arrêter le partage** to revoke their access. Sharing requires the `archive.share` permission.

Files are stored in the selected database. Each upload is limited to 15 MB. Your archive shows only files and folders you own or that another owner has shared with you. Older items without an owner remain stored but hidden, because their original owner cannot be determined safely. Connected users receive private live updates when an item they can access changes.

## Change your profile or password

1. Select your user button at the right side of the toolbar.
2. Choose **Profil**.
3. Update your name, email, phone, or photo, then save the profile.
4. To change the password, enter the current password, enter the new password twice, and choose the update action.

The profile photo is stored in this browser and is not shared with other devices in the current starter.

## Change workspace colors

1. Open **Couleurs** in the sidebar.
2. Set the primary and secondary colors using the color controls.
3. The toolbar uses the primary color; secondary color is used for accents.
4. Use the reset action to restore the default colors.

## Message another user

1. Select the **Messages** icon in the toolbar.
2. Choose an active user from the contacts list.
3. Type a message, or attach one file up to 10 MB, then select **Envoyer**.
4. Select an attachment in the conversation to download it.

Conversations are saved in the configured database and visible only to their participants. The API must be running. In local Development, realtime messaging can use the server's in-memory SignalR transport when Redis is unavailable; Redis is needed for realtime across multiple API instances. Other system notifications continue to appear as temporary app messages.

## Send local email

1. Select the **Mail** icon in the toolbar.
2. Select **Nouveau courrier**, type at least two characters from a user's name or login/email, then choose a matching active user from the suggestions. The app does not show all users before you search.
3. Optionally attach one file up to 10 MB, then select **Envoyer le courrier**.
4. Use **Boîte de réception** and **Envoyés** to read received or sent mail. Select an attachment to download it.

Local email is delivered only inside this app. Messages and attachments are stored in the configured database and are visible only to the sender and recipient.

## Lock your session

The app locks automatically after **30 minutes without activity**. Pointer, keyboard, click, scroll, and touch activity reset the timer. Returning to a tab after the idle limit also triggers the lock.

You can lock it sooner:

1. Select your user button in the toolbar.
2. Choose **Verrouiller la session**.
3. To resume, enter your account password on the lock screen and submit.

## If something is unavailable

- If messages do not arrive live, check that the API is running. For realtime across multiple API instances, also check Redis.
- If a section is missing or access is denied, ask an administrator to review your role permissions.
- If sign-in fails, ask the administrator to confirm the account is active and the password is correct. If your access token expires, sign in again.
