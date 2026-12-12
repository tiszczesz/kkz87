package com.example.cw12_seeker

import android.os.Bundle
import android.widget.AdapterView
import android.widget.ArrayAdapter
import android.widget.SeekBar
import android.widget.Spinner
import android.widget.TextView
import android.widget.Toast

import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import androidx.core.view.ViewCompat
import androidx.core.view.WindowInsetsCompat

class MainActivity : AppCompatActivity() {
    private lateinit var data: Array<String>
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        setContentView(R.layout.activity_main)
        ViewCompat.setOnApplyWindowInsetsListener(findViewById(R.id.main)) { v, insets ->
            val systemBars = insets.getInsets(WindowInsetsCompat.Type.systemBars())
            v.setPadding(systemBars.left, systemBars.top, systemBars.right, systemBars.bottom)
            insets
        }
        data = arrayOf("opcja 1","opcja 2","opcja 3","opcja 4")
        val adapter = ArrayAdapter(this,
            android.R.layout.simple_spinner_item,
            data)
        val seekBar = findViewById<SeekBar>(R.id.seekbar)
        val tvSeekbar = findViewById<TextView>(R.id.tvSeekBar)
        val spinner = findViewById<Spinner>(R.id.spinner)
        val tvResult = findViewById<TextView>(R.id.tvResult)
        spinner.adapter = adapter
        seekBar.progress = 0
        tvSeekbar.text = "0"
        spinner.onItemSelectedListener = object : AdapterView.OnItemSelectedListener {
            override fun onItemSelected(
                parent: AdapterView<*>?,
                view: android.view.View?,
                position: Int,
                id: Long
            ) {
               // Toast.makeText(this@MainActivity, "Selected: ${data[position]}", Toast.LENGTH_SHORT).show()
                tvResult.text = "Wybrano: ${data[position]}"
            }

            override fun onNothingSelected(parent: AdapterView<*>?) {
                Toast.makeText(this@MainActivity, "Nothing Selected", Toast.LENGTH_SHORT).show()
            }
        }
        seekBar.setOnSeekBarChangeListener(object : SeekBar.OnSeekBarChangeListener {
            override fun onProgressChanged(
                p0: SeekBar?,
                p1: Int,
                p2: Boolean
            ) {
               tvSeekbar.text = p1.toString()
            }

            override fun onStartTrackingTouch(p0: SeekBar?) {
                Toast.makeText(this@MainActivity, "Start Tracking", Toast.LENGTH_SHORT).show()
            }

            override fun onStopTrackingTouch(p0: SeekBar?) {
                Toast.makeText(this@MainActivity, "Stop Tracking", Toast.LENGTH_SHORT).show()
            }
        })
//        seekBar.setOnScrollChangeListener { view, i, i1, i2, i3 ->
//            Toast.makeText(this, "Scroll Change: $i", Toast.LENGTH_SHORT).show()
//        }
    }
}