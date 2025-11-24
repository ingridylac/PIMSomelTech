package com.someltech.app.ui;

import android.os.Bundle;
import android.widget.Button;
import android.widget.EditText;
import android.widget.TextView;

import com.someltech.app.R;

public class SupportActivity extends BaseActivity {

    private TextView txtChat;
    private EditText edtMensagem;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_support);
        setupBottomNav(R.id.nav_support);

        txtChat = findViewById(R.id.txtChat);
        edtMensagem = findViewById(R.id.edtMensagem);
        Button btnEnviar = findViewById(R.id.btnEnviar);

        // Mensagem inicial
        txtChat.setText("Olá! 👋 Sou a Someltech, sua assistente virtual.\nComo posso ajudar você hoje?\n\n" +
                "Exemplos:\n- Minha internet está lenta\n- Quero trocar meu plano\n- Estou sem sinal\n");

        btnEnviar.setOnClickListener(v -> {
            String pergunta = edtMensagem.getText().toString().trim();
            if (pergunta.isEmpty()) return;

            txtChat.append("\n\nVocê: " + pergunta);

            // TODO: aqui você chama a IA (HTTP para sua API / HuggingFace / etc.)
            txtChat.append("\n\nSomeltech: (resposta da IA aqui...)");

            edtMensagem.setText("");
        });
    }
}
