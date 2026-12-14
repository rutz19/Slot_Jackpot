# Submission handoff

The project is prepared locally. **Public GitHub upload is left to you, as requested.**

## Before uploading

- Open MainGame in Unity and play it yourself.
- Launch the committed WebGL build using Play-WebGL.cmd.
- Read README, architecture notes, tests and interview guide; customize any explanation to match your understanding.
- Check `git status` and `git log --oneline` from this project folder.
- Keep `Assets` (including .meta files), `Packages`, `ProjectSettings`, `Build/WebGL`, README, Documentation and Tools.
- Do not upload Library, Temp, Logs, UserSettings or local TestResults. `.gitignore` already excludes them.

## Publish while preserving the existing commit history

1. Create an **empty public** repository on GitHub, for example `unity-slot-game`. Do not initialize a second README, .gitignore or license there.
2. Open a terminal in this project folder. It already contains a local `.git` repository with milestone commits.
3. Replace YOUR-USERNAME and run:

```sh
git remote add origin https://github.com/YOUR-USERNAME/unity-slot-game.git
git push -u origin main
```

If `origin` already exists, inspect it with `git remote -v` before changing it. Authenticate through your normal GitHub flow. Do not paste access tokens into source files or README.

4. Verify the repository is public by opening its URL in a signed-out/private browser.
5. Confirm `Build/WebGL/index.html`, its nested Build files, `Assets/Scenes/MainGame.unity`, README and the commits are present.
6. Submit the public repository URL through the evaluator's requested channel. Add a playable URL only after you have deployed and tested it.

**Avoid dragging files into GitHub's browser uploader:** that loses the prepared history. Push the local repository. The delivery ZIP includes its hidden `.git` folder; extract the full folder, including hidden entries. Do not run `git init` to replace the existing repository.

## Optional playable hosting

Upload the contents of `Build/WebGL` to a static host. The index and nested Build folder must remain together. The current uncompressed build does not require custom gzip/Brotli headers. Test a fresh browser load and a spin before sharing the URL. A repository URL by itself does not automatically host the game.

## Submission message template

"Here is my Unity slot game assignment: [public repository URL]. The repository contains the complete Unity 6000.7.0f1 project, the playable WebGL build under Build/WebGL, setup instructions, architecture notes and automated tests. [Optional verified playable URL.]"

Replace bracketed text and only make claims you have verified. Do not send this template unchanged.
