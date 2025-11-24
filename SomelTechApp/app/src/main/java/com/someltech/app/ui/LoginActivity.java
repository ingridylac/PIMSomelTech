package com.someltech.app.ui;

import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.widget.Button;
import android.widget.EditText;
import android.widget.TextView;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.someltech.app.R;

public class LoginActivity extends AppCompatActivity {

    private EditText edtLogin;
    private EditText edtSenha;
    private Button btnEntrar;
    private TextView txtCadastrar;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_login);   // layout da tela de login

        edtLogin   = findViewById(R.id.edtLogin);
        edtSenha   = findViewById(R.id.edtSenha);
        btnEntrar  = findViewById(R.id.btnEntrar);
        txtCadastrar = findViewById(R.id.txtCadastrar);

        // 🔐 LOGIN (por enquanto só valida se está preenchido e entra)
        btnEntrar.setOnClickListener(v -> {
            String login = edtLogin.getText().toString().trim();
            String senha = edtSenha.getText().toString().trim();

            if (login.isEmpty() || senha.isEmpty()) {
                Toast.makeText(this, "Preencha login e senha", Toast.LENGTH_SHORT).show();
                return;
            }

            // TODO: aqui depois você chama a API do seu sistema web/desktop
            // e valida usuário/senha no mesmo banco.

            // Se deu certo, vai para a tela principal (MainActivity)
            Intent i = new Intent(this, MainActivity.class);
            i.putExtra("login", login);
            startActivity(i);
            finish(); // fecha o login para não voltar com botão de voltar
        });

        // 🆕 "Não é cliente ainda? Cadastre-se aqui"
        txtCadastrar.setOnClickListener(v -> {
            // 👉 coloque aqui a URL de cadastro do seu sistema web
            String urlCadastro = "https://SEU_SITE_AQUI.com/conta/cadastro";
            Intent i = new Intent(Intent.ACTION_VIEW, Uri.parse(urlCadastro));
            startActivity(i);
        });
    }
}
