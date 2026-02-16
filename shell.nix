{ pkgs ? import <nixpkgs> {} }:
pkgs.mkShell {
  buildInputs = with pkgs; [
    dotnet-sdk_8
    postgresql_16
    dotnet-ef
    playwright
    google-chrome
  ];

  shellHook = ''
    export PGDATA="$PWD/db_data"
    if [ ! -d "$PGDATA" ]; then
      initdb -D "$PGDATA" --auth=trust --no-local
    fi
    # Pokrece postgres na portu 5432 u pozadini
    pg_ctl -D "$PGDATA" -l logfile -o "-k /tmp" start
  '';
}

#     Komande

#     dotnet ef migrations add DodatiNoviModeli
#     dotnet ef database update
#     dotnet run
#     dotnet test ali u test folderu


#     http://localhost:5239/swagger/index.html
