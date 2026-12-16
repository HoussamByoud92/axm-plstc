# SI Plastique — V2 Kaspersky et UUID (préproduction)

## 1. Identifier Kaspersky sur le serveur (PowerShell administrateur)

```powershell
Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\*','HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\*' |
  Where-Object { $_.DisplayName -match 'Kaspersky' } | Select-Object DisplayName,DisplayVersion,InstallLocation
Get-ChildItem 'C:\Program Files\Kaspersky Lab','C:\Program Files (x86)\Kaspersky Lab' -Recurse -File -Include kavshell.exe,avp.com -ErrorAction SilentlyContinue | Select-Object FullName
```

Ne pas installer ClamAV. Ne pas désactiver Defender ni les protections existantes. Aucun repli silencieux vers un autre moteur. Vérifier avec l'équipe sécurité la politique de coexistence, les signatures et les droits du compte d'exécution.

## 2. Configurer les deux Web.config

- `Security.KasperskyProfile` : `KSWS` (Kaspersky Security for Windows Server, kavshell.exe) ou `KES` (Kaspersky Endpoint Security for Windows, avp.com).
- `Security.KasperskyExecutable` : chemin absolu réel, vide par défaut. Le binaire et son répertoire doivent être protégés contre l'écriture par les comptes IIS.
- `Security.AntivirusStaging` : répertoire local dédié précréé, hors de TOUT site web / répertoire virtuel, sans partage ni exécution; différent pour chaque portail. ACL limitées au pool applicatif concerné (modification), service Kaspersky selon ses besoins, SYSTEM et administrateurs. Pas d'exclusion antivirus, pas de lien symbolique/jonction ni de parent modifiable par un tiers.
- `Security.KesCleanReportPattern` : uniquement KES; contrat de rapport complet à configurer et homologuer pour la version/langue installée. Vide par défaut = refus. Ne pas utiliser une expression générique ni uniquement le code de retour.

### KSWS (profil par défaut)
Le helper utilise une analyse synchrone `kavshell.exe SCAN "<fichier>" /FA /AI:REPORT /AS:REPORT /NOICHECKER /NOISWIFT /W:"<rapport>"`. Le code 0 est documenté comme succès sans menace; les codes non nuls (y compris analyse incomplète, objets non analysés, erreurs) sont refusés. Un rapport non vide et le fichier original inchangé sont également exigés. Vérifier sur la version exacte et en présence de la politique KSC. Références : https://support.kaspersky.com/KSWS/11/en-US/146726.htm et https://support.kaspersky.com/ksws/11.0.1/en-us/admguide.pdf .

### KES (adaptateur conditionnel)
Le helper lance `avp.com SCAN "<fichier>" /i0 /fa /iChecker=off /iSwift=off /RA:"<rapport>"`. Le code 0 seul n'est pas une preuve suffisante. Il faut un rapport complet spécifique à l'installation : obtenir les rapports d'un fichier sain, d'une détection, d'un échec, d'un fichier non analysé et d'une analyse interrompue; faire homologuer un motif .NET qui correspond à l'intégralité du rapport sain UNIQUEMENT, avec le jeton littéral `{FILE}` (remplacé par le chemin exact échappé du fichier de transit). Le motif doit imposer analyse terminée, objet effectivement analysé, zéro détection, zéro erreur, zéro objet ignoré; si ces indications ne sont pas disponibles, ne pas activer ce profil et utiliser une interface de verdict documentée/validée pour la version installée. XML-encoder le motif dans Web.config. Aucun motif fictif fourni. Voir https://support.kaspersky.com/KESWin/11/en-US/181236.htm .

Kaspersky documente l'administration CLI en mode administrateur; tester sous l'identité réelle du pool IIS, ne pas donner les droits administrateur au pool. Si nécessaire, faire configurer les droits granulaires autorisés par Kaspersky ou un service de scan dédié à privilèges limités, avec une interface authentifiée et un contrat de verdict vérifiable. Le service intermédiaire n'est pas livré. Le helper refuse l'accès en cas de configuration manquante ou insuffisante.

Les fichiers sont écrits en transit sous nom aléatoire, analysés avec délai maximal de 60 s (2 scans simultanés par processus), comparés octet par octet puis supprimés. Un nettoyage supervisé du transit en cas d'arrêt/recyclage est requis. Les fichiers déposés ne sont publiés qu'après réussite. Les fichiers téléchargés via le helper sont réanalysés. Vérifier la politique d'analyse des archives, fichiers chiffrés, objets non analysés et limites de taille/temps; ne pas accepter un scan partiel. Aucun test réel de l'antivirus n'a été exécuté ici.

## 3. SQL — Vul-1

1. Sauvegarder la base et confirmer le schéma réel avec le DBA. Le modèle EDMX fourni identifie dbo.Operators et dbo.PBagConsumers (Id entier, CodeDeclarant entier). Il n'y a pas de dump SQL de production fourni.
2. Exécuter `SQL/01_PublicIds.sql` en préproduction avec un compte DBA dans la base réellement utilisée. Le script transactionnel ajoute une colonne UUID NOT NULL à chaque table, génère des valeurs aléatoires pour les lignes existantes et futures et crée deux index uniques. Ne pas relancer sans vérifier si les colonnes existent déjà. Les clés primaires et les relations ne sont pas changées. Prévoir une fenêtre de maintenance et l'espace journal SQL.
3. Déployer les nouvelles DLL DataAccess, Helpers et les portails compilés en Release. Le code résout l'UUID via une requête EF paramétrée qui filtre également CodeDeclarant. Les quatre types d'opérateurs sont vérifiés. Les liens connus des cinq pages détail déclarant génèrent l'UUID; les anciennes URL numériques sont refusées. Les autres endpoints, actions postback et le portail interne restent à inventorier/migrer, leurs contrôles d'accès existants restent requis. Des identifiants entiers peuvent encore être visibles ailleurs. Les listes font des lectures SQL supplémentaires; mesurer la performance.
4. Tester les nouveaux liens, les anciens liens numériques, UUID inconnus, deux propriétaires, chaque type d'opérateur, création de nouvelles lignes et workflows existants. Les colonnes ajoutées peuvent rester lors d'un retour à la version précédente sécurisée; ne jamais régénérer les UUID en service.

## 4. Validation obligatoire

Compiler sous .NET Framework 4.7.2 et tester SQL/IIS/antivirus sur Windows. Tests : fichier sain, détection de test antivirus contrôlée, fichier non analysable, service indisponible, timeout, accès non autorisé et limites de taille. Vérifier que ni stockage métier ni réponse de téléchargement n'ont lieu si l'analyse échoue. La version exacte de Kaspersky, les rapports KES, les droits IIS et le schéma de production ne sont pas fournis. Version candidate, non homologuée. Les autres réserves de SECURITE_DEPLOIEMENT.md restent applicables.
