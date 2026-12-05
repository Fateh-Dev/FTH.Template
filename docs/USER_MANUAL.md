# Template App — User Manual

This manual describes the current generic workspace screens. The interface supports French and Arabic; names below use the French labels currently shown in the toolbar and navigation.

## Sign in

1. Open the application in your browser.
2. Enter your account email and password.
3. Select **Se connecter**.

The initial administrator email is `admin@template-app.local`. The person who prepared the database should provide the initial password. In Development only, the migrator uses `ChangeMe123!` if no seed password was configured. Change it before the app is shared.

After a successful sign-in, the app keeps a JWT access token in the current browser tab for authenticated API and live SignalR requests. Closing that tab clears the stored token. Locking the session clears its token; enter your password to authenticate again and resume. If the token expires, sign in again.

On refresh, the app verifies a saved token before showing the dashboard or sign-in screen. Signing out clears the browser token and returns to sign-in immediately.

## Navigate the workspace

Use the left navigation to open:

- **Dashboard** for the workspace overview.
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
